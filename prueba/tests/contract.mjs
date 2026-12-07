import { readFile, writeFile } from 'node:fs/promises';
import { createRequire } from 'node:module';
import { fileURLToPath, pathToFileURL } from 'node:url';
import assert from 'node:assert/strict';

const require = createRequire(new URL('../src/frontend/package.json', import.meta.url));
const parser = require('@apidevtools/swagger-parser');
const typeModule = await import(pathToFileURL(require.resolve('openapi-typescript')).href);
const typegen = typeof typeModule.default === 'function' ? typeModule.default : typeModule.default.default;
const astToString = typeModule.astToString ?? typeModule.default.astToString;
const Ajv = require('ajv/dist/2020').default;
const addFormats = require('ajv-formats');
const contractPath = new URL('../especificacion/contracts/openapi.json', import.meta.url);
const output = new URL('../src/frontend/src/app/api-schema.ts', import.meta.url);
const contract = JSON.parse(await readFile(contractPath, 'utf8'));
await parser.validate(structuredClone(contract));
console.log('PASS: full OpenAPI document validation');
const generated = astToString(await typegen(structuredClone(contract)));
if (process.argv.includes('--generate')) {
  await writeFile(output, generated); console.log('Generated Angular transport types'); process.exit(0);
}
assert.equal((await readFile(output, 'utf8')).replaceAll('\r\n', '\n'), generated.replaceAll('\r\n', '\n'), 'Generated Angular types are stale; run npm run contract:generate');
console.log('PASS: generated Angular transport types are current');
if (process.argv.includes('--offline')) process.exit(0);

const base = process.env.API_URL ?? 'http://127.0.0.1:5080';
const runtime = await (await fetch(`${base}/openapi/v1.json`)).json();
function resolve(schema, document) {
  while (schema?.$ref) schema = schema.$ref.slice(2).split('/').reduce((value, key) => value[key.replaceAll('~1', '/').replaceAll('~0', '~')], document);
  return schema;
}
function shape(schema, document) {
  schema = resolve(schema, document);
  if (!schema) return {};
  if (schema.anyOf || schema.oneOf || schema.allOf) {
    const candidates = (schema.anyOf ?? schema.oneOf ?? schema.allOf).filter(s => s.type !== 'null');
    if (candidates.length === 1) return shape(candidates[0], document);
  }
  const result = {};
  for (const key of ['type', 'format', 'enum']) if (schema[key] !== undefined) result[key] = Array.isArray(schema[key]) ? [...schema[key]].sort() : schema[key];
  if (Array.isArray(result.type)) result.type = result.type.filter(t => t !== 'null')[0];
  if (!result.type && result.enum?.every(v => typeof v === 'string')) result.type = 'string';
  if (result.format === 'int32' || result.format === 'int64') delete result.format;
  if (schema.required?.length) result.required = [...schema.required].sort();
  if (schema.properties) result.properties = Object.fromEntries(Object.entries(schema.properties).map(([k,v]) => [k, shape(v, document)]));
  if (schema.items) result.items = shape(schema.items, document);
  if (schema.additionalProperties && typeof schema.additionalProperties === 'object') result.additionalProperties = shape(schema.additionalProperties, document);
  return result;
}
const ajv = new Ajv({ strict: false, allErrors: true }); addFormats(ajv);
const definitions = JSON.parse(JSON.stringify(contract.components.schemas).replaceAll('#/components/schemas/', '#/$defs/'));
function validate(value, schema, label) {
  const root = JSON.parse(JSON.stringify(schema).replaceAll('#/components/schemas/', '#/$defs/'));
  const validator = ajv.compile({ ...root, $defs: definitions });
  assert(validator(value), `${label}: ${JSON.stringify(validator.errors)}`);
}
const implemented = [];
for (const [path, pathItem] of Object.entries(runtime.paths)) {
  for (const [method, operation] of Object.entries(pathItem)) {
    if (!['get','post','put','patch','delete'].includes(method)) continue;
    const target = contract.paths[path]?.[method]; assert(target, `Unexpected API operation ${method} ${path}`);
    assert.equal(operation.operationId, target.operationId);
    assert.equal(target['x-delivery-status'], 'implemented', `${operation.operationId} must be marked implemented in the contract`);
    implemented.push(operation.operationId);
    function parameters(item, op, document) {
      return [...(item.parameters ?? []), ...(op.parameters ?? [])].map(p => resolve(p,document)).map(p => ({name:p.name,in:p.in,required:p.required ?? false,schema:shape(p.schema,document)})).sort((a,b)=>a.name.localeCompare(b.name));
    }
    assert.deepEqual(parameters(pathItem,operation,runtime),parameters(contract.paths[path],target,contract),`${operation.operationId} parameter drift`);
    if (target.requestBody) {
      const expected = target.requestBody.content['application/json'].schema;
      const actual = operation.requestBody.content['application/json'].schema;
      assert.deepEqual(shape(actual,runtime),shape(expected,contract), `${operation.operationId} request shape drift`);
    }
    for (const [status, response] of Object.entries(target.responses)) {
      if (status === 'default') continue;
      const actual = operation.responses[status]; assert(actual, `${operation.operationId} missing response ${status}`);
      const expected = resolve(response,contract);
      for (const [contentType, media] of Object.entries(expected.content ?? {})) {
        assert(actual.content?.[contentType], `${operation.operationId} missing ${contentType}`);
        assert.deepEqual(shape(actual.content[contentType].schema,runtime),shape(media.schema,contract), `${operation.operationId} ${status} response shape drift`);
      }
    }
  }
}
for (const item of Object.values(contract.paths)) for (const operation of Object.values(item)) {
  if (operation['x-delivery-status'] === 'implemented') assert(implemented.includes(operation.operationId), `Missing implemented operation ${operation.operationId}`);
}
console.log(`PASS: ${implemented.length} implemented operation IDs, paths, request/response types, formats and enums match runtime OpenAPI`);
const pending = Object.values(contract.paths).flatMap(item => Object.values(item)).filter(op=>op['x-delivery-status']==='planned').map(op=>op.operationId);
console.log(`PENDING operations: ${pending.length ? pending.join(', ') : 'none'}`);
async function request(method,path,body,operationId,status) {
  const response = await fetch(`${base}${path}`, {method,headers:body === undefined ? {} : {'content-type':'application/json'},body:body === undefined ? undefined : JSON.stringify(body)});
  assert.equal(response.status,status, `${method} ${path}: ${await response.clone().text()}`);
  const result = await response.json();
  const operation = Object.values(contract.paths).flatMap(item=>Object.values(item)).find(op=>op.operationId===operationId);
  const target = resolve(operation.responses[String(status)],contract);
  const media = Object.entries(target.content)[0]; assert.equal(response.headers.get('content-type').split(';')[0],media[0]);
  validate(result,media[1].schema,`${operationId} ${status}`); return result;
}
await request('GET','/api/health',undefined,'getHealth',200);
const context = await request('GET','/api/context',undefined,'getApplicationContext',200);
const quote = await request('POST','/api/quotes',{businessName:'Synthetic Contract Office',businessType:'office',insuredValue:'500000.01',startDate:context.minimumStartDate},'createQuote',201);
await request('GET',`/api/quotes/${quote.id}`,undefined,'getQuote',200);
await request('POST',`/api/quotes/${quote.id}/issue`,undefined,'issuePolicy',409);
await request('POST',`/api/quotes/${quote.id}/review`,{decision:'approved',reason:'Synthetic contract verification.'},'reviewQuote',200);
const policy = await request('POST',`/api/quotes/${quote.id}/issue`,undefined,'issuePolicy',201);
await request('GET',`/api/policies/${policy.id}`,undefined,'getPolicy',200);
await request('POST',`/api/quotes/${quote.id}/issue`,undefined,'issuePolicy',409);
await request('POST','/api/quotes',{businessName:'Synthetic Invalid',businessType:'office',insuredValue:'9999.99',startDate:context.minimumStartDate},'createQuote',400);
console.log('PASS: actual success/error payloads validate against the committed JSON schemas');

const endorsed = await request('POST',`/api/policies/${policy.id}/endorsements`,{insuredValue:'600000.00',effectiveDate:context.businessDate,reason:'Synthetic contract endorsement.',expectedVersion:1},'endorsePolicy',200);
assert.equal(endorsed.version,2);
await request('POST',`/api/policies/${policy.id}/endorsements`,{insuredValue:'100000.00',effectiveDate:context.businessDate,reason:'Synthetic stale request.',expectedVersion:1},'endorsePolicy',409);
console.log('PASS: endorsement success and stale-version payload schemas');

const cancelled = await request('POST',`/api/policies/${policy.id}/cancellations`,{effectiveDate:context.businessDate,reason:'Synthetic contract cancellation.',expectedVersion:2},'cancelPolicy',200);
assert.equal(cancelled.version,3); assert.equal(cancelled.status,'cancelled'); assert.equal(cancelled.annualPremiumInForce,'0.00');
await request('POST',`/api/policies/${policy.id}/cancellations`,{effectiveDate:context.businessDate,reason:'Synthetic duplicate cancellation.',expectedVersion:3},'cancelPolicy',409);
await request('POST',`/api/policies/${policy.id}/endorsements`,{insuredValue:'100000.00',effectiveDate:context.businessDate,reason:'Synthetic forbidden change.',expectedVersion:3},'endorsePolicy',409);
console.log('PASS: cancellation success, repeat rejection and post-cancellation endorsement schemas');

const policyPage = await request('GET',`/api/policies?search=${encodeURIComponent(policy.policyNumber)}&status=cancelled&page=1&pageSize=1`,undefined,'searchPolicies',200);
assert.equal(policyPage.totalCount,1); assert.equal(policyPage.items[0].id,policy.id); assert.equal(policyPage.items[0].annualPremiumInForce,'0.00');
const emptyPage = await request('GET',`/api/policies?search=${encodeURIComponent(policy.policyNumber)}&page=2&pageSize=1`,undefined,'searchPolicies',200);
assert.equal(emptyPage.totalCount,1); assert.equal(emptyPage.items.length,0);
await request('GET','/api/policies?page=0',undefined,'searchPolicies',400);
await request('GET','/api/policies?status=0',undefined,'searchPolicies',400);
console.log('PASS: search, out-of-range page and invalid-query payload schemas');
