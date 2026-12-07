export interface paths {
    "/api/health": {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        /** Check application and persistence readiness */
        get: operations["getHealth"];
        put?: never;
        post?: never;
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/context": {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        /** Get authoritative date constraints and current review rule */
        get: operations["getApplicationContext"];
        put?: never;
        post?: never;
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/quotes": {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        get?: never;
        put?: never;
        /**
         * Create and rate a persistent quote
         * @description Start date is the UTC business date through 60 days ahead, inclusive. Snapshot pricing and review rules. Valid for exactly 30 days from creation, excluding the expiry instant.
         */
        post: operations["createQuote"];
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/quotes/{quoteId}": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        /** Retrieve a quote and its review and issuance state */
        get: operations["getQuote"];
        put?: never;
        post?: never;
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/quotes/{quoteId}/review": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        get?: never;
        put?: never;
        /**
         * Approve or reject a quote awaiting human review
         * @description Only a pending unexpired quote may be reviewed. The server records agent-demo, the UTC instant, decision, and reason. A review decision never extends quote validity.
         */
        post: operations["reviewQuote"];
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/quotes/{quoteId}/issue": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        get?: never;
        put?: never;
        /**
         * Issue exactly one policy from an eligible quote
         * @description No body. Preserve quote premium and term. Create the policy, initial immutable version, and issue movement atomically. A duplicate returns 409 QUOTE_ALREADY_ISSUED with existingPolicyId when known. Quote expiry and review are enforced server-side within the transaction.
         */
        post: operations["issuePolicy"];
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/policies": {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        /**
         * Search policies and filter by date-derived status
         * @description Case-insensitive substring match against policy number OR business name. Order by policy number ascending, then ID. Empty/out-of-range pages retain totalCount. Status uses the UTC business date.
         */
        get: operations["searchPolicies"];
        put?: never;
        post?: never;
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/policies/{policyId}": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        /** Get current policy projection, versions, and premium movements */
        get: operations["getPolicy"];
        put?: never;
        post?: never;
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/policies/{policyId}/endorsements": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        get?: never;
        put?: never;
        /**
         * Change insured value with a prorated premium movement
         * @description Effective date must be today or later and within the term. Delivery restriction: changes must be entered in nondecreasing effective-date order; a recorded cancellation closes further changes. Append version and signed movement atomically. Future versions do not replace current values early.
         */
        post: operations["endorsePolicy"];
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
    "/api/policies/{policyId}/cancellations": {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        get?: never;
        put?: never;
        /**
         * Record effective cancellation and its prorated refund
         * @description Use the annual premium effective at cancellation, not an outdated initial premium. Delivery restriction: chronological entry; accepting cancellation closes the change sequence. Status changes on the effective date, not early.
         */
        post: operations["cancelPolicy"];
        delete?: never;
        options?: never;
        head?: never;
        patch?: never;
        trace?: never;
    };
}
export type webhooks = Record<string, never>;
export interface components {
    schemas: {
        /** Format: uuid */
        Id: string;
        /**
         * Format: date
         * @description Calendar date; never convert through a time zone
         */
        Date: string;
        /**
         * Format: date-time
         * @description UTC instant; display in the viewer's detected time zone
         */
        UtcInstant: string;
        /** @description Signed EUR amount, exactly two decimal places; normalize negative zero to 0.00 */
        Money: string;
        NonNegativeMoney: string;
        /** @description EUR 10000.00 through 2000000.00 inclusive, exactly two decimals */
        InsuredValue: string;
        /** @enum {string} */
        BusinessType: "office" | "retailShop" | "restaurant" | "workshop";
        /** @enum {string} */
        PolicyStatus: "active" | "cancelled" | "expired";
        /** @enum {string} */
        ChangeType: "issue" | "endorsement" | "cancellation";
        /** @description Wire length 1-500; trim for storage; whitespace-only is invalid */
        Reason: string;
        /** @description Wire length 1-200; trim for storage; synthetic examples only */
        BusinessName: string;
        Health: {
            /** @constant */
            status: "healthy";
        };
        ReviewRule: {
            ruleId: string;
            threshold: components["schemas"]["NonNegativeMoney"];
            /** @constant */
            comparison: "greaterThan";
        };
        ApplicationContext: {
            serverTime: components["schemas"]["UtcInstant"];
            businessDate: components["schemas"]["Date"];
            /** @constant */
            businessTimeZone: "UTC";
            minimumStartDate: components["schemas"]["Date"];
            maximumStartDate: components["schemas"]["Date"];
            /** @constant */
            currency: "EUR";
            reviewRule: components["schemas"]["ReviewRule"];
        };
        CreateQuoteRequest: {
            businessName: components["schemas"]["BusinessName"];
            businessType: components["schemas"]["BusinessType"];
            insuredValue: components["schemas"]["InsuredValue"];
            startDate: components["schemas"]["Date"];
        };
        ReviewQuoteRequest: {
            /** @enum {string} */
            decision: "approved" | "rejected";
            reason: components["schemas"]["Reason"];
        };
        ReviewDecision: {
            /** @enum {string} */
            decision: "approved" | "rejected";
            reason: components["schemas"]["Reason"];
            /** @constant */
            actor: "agent-demo";
            recordedAt: components["schemas"]["UtcInstant"];
        };
        QuoteReview: {
            ruleId: string;
            threshold: components["schemas"]["NonNegativeMoney"];
            required: boolean;
            explanation: string;
            /** @enum {string} */
            state: "notRequired" | "pending" | "approved" | "rejected";
            decision?: components["schemas"]["ReviewDecision"];
        };
        Quote: {
            id: components["schemas"]["Id"];
            businessName: components["schemas"]["BusinessName"];
            businessType: components["schemas"]["BusinessType"];
            insuredValue: components["schemas"]["InsuredValue"];
            startDate: components["schemas"]["Date"];
            endDate: components["schemas"]["Date"];
            endDateExclusive: components["schemas"]["Date"];
            annualPremium: components["schemas"]["NonNegativeMoney"];
            /** @constant */
            currency: "EUR";
            createdAt: components["schemas"]["UtcInstant"];
            expiresAt: components["schemas"]["UtcInstant"];
            ratingRuleId: string;
            /** @enum {string} */
            status: "ready" | "pendingReview" | "approved" | "rejected" | "issued" | "expired";
            review: components["schemas"]["QuoteReview"];
            policyId?: components["schemas"]["Id"];
        };
        EndorsePolicyRequest: {
            insuredValue: components["schemas"]["InsuredValue"];
            effectiveDate: components["schemas"]["Date"];
            reason: components["schemas"]["Reason"];
            expectedVersion: number;
        };
        CancelPolicyRequest: {
            effectiveDate: components["schemas"]["Date"];
            reason: components["schemas"]["Reason"];
            expectedVersion: number;
        };
        PolicyVersion: {
            id: components["schemas"]["Id"];
            sequence: number;
            type: components["schemas"]["ChangeType"];
            effectiveDate: components["schemas"]["Date"];
            insuredValue: components["schemas"]["InsuredValue"];
            annualPremium: components["schemas"]["NonNegativeMoney"];
            recordedAt: components["schemas"]["UtcInstant"];
            /** @constant */
            actor: "agent-demo";
            reason: components["schemas"]["Reason"];
        };
        PremiumMovement: {
            id: components["schemas"]["Id"];
            versionSequence: number;
            type: components["schemas"]["ChangeType"];
            amount: components["schemas"]["Money"];
            effectiveDate: components["schemas"]["Date"];
            recordedAt: components["schemas"]["UtcInstant"];
            /** @constant */
            actor: "agent-demo";
            reason: components["schemas"]["Reason"];
        };
        PolicySummary: {
            id: components["schemas"]["Id"];
            policyNumber: string;
            quoteId: components["schemas"]["Id"];
            businessName: components["schemas"]["BusinessName"];
            businessType: components["schemas"]["BusinessType"];
            startDate: components["schemas"]["Date"];
            endDate: components["schemas"]["Date"];
            endDateExclusive: components["schemas"]["Date"];
            /** @constant */
            currency: "EUR";
            status: components["schemas"]["PolicyStatus"];
            coverageHasStarted: boolean;
            insuredValue: components["schemas"]["InsuredValue"];
            annualPremiumInForce: components["schemas"]["NonNegativeMoney"];
            version: number;
            issuedAt: components["schemas"]["UtcInstant"];
            scheduledCancellationDate?: components["schemas"]["Date"];
        };
        PolicyDetail: {
            id: components["schemas"]["Id"];
            policyNumber: string;
            quoteId: components["schemas"]["Id"];
            businessName: components["schemas"]["BusinessName"];
            businessType: components["schemas"]["BusinessType"];
            startDate: components["schemas"]["Date"];
            endDate: components["schemas"]["Date"];
            endDateExclusive: components["schemas"]["Date"];
            /** @constant */
            currency: "EUR";
            status: components["schemas"]["PolicyStatus"];
            coverageHasStarted: boolean;
            insuredValue: components["schemas"]["InsuredValue"];
            annualPremiumInForce: components["schemas"]["NonNegativeMoney"];
            version: number;
            issuedAt: components["schemas"]["UtcInstant"];
            scheduledCancellationDate?: components["schemas"]["Date"];
            /** @description Immutable snapshots ordered by sequence */
            versions: components["schemas"]["PolicyVersion"][];
            /** @description Immutable movements ordered by versionSequence */
            movements: components["schemas"]["PremiumMovement"][];
        };
        PolicyPage: {
            items: components["schemas"]["PolicySummary"][];
            totalCount: number;
            page: number;
            pageSize: number;
        };
        Problem: {
            /** Format: uri */
            type: string;
            title: string;
            status: number;
            detail: string;
            /** @enum {string} */
            code: "VALIDATION_FAILED" | "QUOTE_NOT_FOUND" | "POLICY_NOT_FOUND" | "RESOURCE_NOT_FOUND" | "QUOTE_EXPIRED" | "QUOTE_ALREADY_ISSUED" | "QUOTE_REVIEW_REQUIRED" | "QUOTE_REJECTED" | "QUOTE_REVIEW_NOT_PENDING" | "POLICY_NOT_ACTIVE" | "POLICY_CHANGE_CLOSED" | "CHANGE_ORDER_CONFLICT" | "VERSION_CONFLICT" | "SERVICE_UNAVAILABLE" | "PERSISTENCE_BUSY" | "INTERNAL_ERROR" | "METHOD_NOT_ALLOWED" | "UNSUPPORTED_MEDIA_TYPE";
            traceId: string;
            errors: {
                [key: string]: string[];
            };
            existingPolicyId?: components["schemas"]["Id"];
        };
    };
    responses: {
        /** @description Malformed request, binding failure, unknown JSON member, or validation failure; code VALIDATION_FAILED */
        ValidationError: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
        /** @description Quote or policy not found; code QUOTE_NOT_FOUND or POLICY_NOT_FOUND */
        NotFound: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
        /** @description Business state or concurrency conflict; stable operation-specific code described in api.md */
        Conflict: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
        /** @description Unexpected failure; generic safe INTERNAL_ERROR detail, never an exception or SQL message */
        InternalError: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
        /** @description Temporary service/persistence unavailability; code SERVICE_UNAVAILABLE or PERSISTENCE_BUSY */
        ServiceUnavailable: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
        /** @description Other HTTP failures, including unsupported media type or method; same Problem envelope */
        OtherError: {
            headers: {
                [name: string]: unknown;
            };
            content: {
                "application/problem+json": components["schemas"]["Problem"];
            };
        };
    };
    parameters: {
        QuoteId: components["schemas"]["Id"];
        PolicyId: components["schemas"]["Id"];
    };
    requestBodies: never;
    headers: never;
    pathItems: never;
}
export type $defs = Record<string, never>;
export interface operations {
    getHealth: {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Ready */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    /**
                     * @example {
                     *       "status": "healthy"
                     *     }
                     */
                    "application/json": components["schemas"]["Health"];
                };
            };
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    getApplicationContext: {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Current application context */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    /**
                     * @example {
                     *       "serverTime": "2026-12-07T15:00:00Z",
                     *       "businessDate": "2026-12-07",
                     *       "businessTimeZone": "UTC",
                     *       "minimumStartDate": "2026-12-07",
                     *       "maximumStartDate": "2027-02-05",
                     *       "currency": "EUR",
                     *       "reviewRule": {
                     *         "ruleId": "high-value-v1",
                     *         "threshold": "500000.00",
                     *         "comparison": "greaterThan"
                     *       }
                     *     }
                     */
                    "application/json": components["schemas"]["ApplicationContext"];
                };
            };
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    createQuote: {
        parameters: {
            query?: never;
            header?: never;
            path?: never;
            cookie?: never;
        };
        requestBody: {
            content: {
                /**
                 * @example {
                 *       "businessName": "Synthetic River Office",
                 *       "businessType": "office",
                 *       "insuredValue": "500000.01",
                 *       "startDate": "2026-12-07"
                 *     }
                 */
                "application/json": components["schemas"]["CreateQuoteRequest"];
            };
        };
        responses: {
            /** @description Quote created */
            201: {
                headers: {
                    /** @description Relative quote retrieval URL */
                    Location?: string;
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["Quote"];
                };
            };
            400: components["responses"]["ValidationError"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    getQuote: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Quote found */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["Quote"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    reviewQuote: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        requestBody: {
            content: {
                /**
                 * @example {
                 *       "decision": "approved",
                 *       "reason": "Synthetic exposure reviewed."
                 *     }
                 */
                "application/json": components["schemas"]["ReviewQuoteRequest"];
            };
        };
        responses: {
            /** @description Review decision recorded */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["Quote"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            409: components["responses"]["Conflict"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    issuePolicy: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                quoteId: components["parameters"]["QuoteId"];
            };
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Policy issued */
            201: {
                headers: {
                    /** @description Relative policy retrieval URL */
                    Location?: string;
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["PolicyDetail"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            /** @description Quote expiry, review, rejection, or duplicate-issuance conflict */
            409: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/problem+json": components["schemas"]["Problem"];
                };
            };
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    searchPolicies: {
        parameters: {
            query?: {
                /** @description Trimmed substring; empty means no search filter */
                search?: string;
                status?: components["schemas"]["PolicyStatus"];
                page?: number;
                pageSize?: number;
            };
            header?: never;
            path?: never;
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Paginated policies */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    /**
                     * @example {
                     *       "items": [],
                     *       "totalCount": 0,
                     *       "page": 1,
                     *       "pageSize": 20
                     *     }
                     */
                    "application/json": components["schemas"]["PolicyPage"];
                };
            };
            400: components["responses"]["ValidationError"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    getPolicy: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        requestBody?: never;
        responses: {
            /** @description Policy found */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["PolicyDetail"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    endorsePolicy: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        requestBody: {
            content: {
                /**
                 * @example {
                 *       "insuredValue": "200000.00",
                 *       "effectiveDate": "2027-07-01",
                 *       "reason": "Synthetic contents increase.",
                 *       "expectedVersion": 1
                 *     }
                 */
                "application/json": components["schemas"]["EndorsePolicyRequest"];
            };
        };
        responses: {
            /** @description Version and premium movement recorded */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["PolicyDetail"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            409: components["responses"]["Conflict"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
    cancelPolicy: {
        parameters: {
            query?: never;
            header?: never;
            path: {
                policyId: components["parameters"]["PolicyId"];
            };
            cookie?: never;
        };
        requestBody: {
            content: {
                /**
                 * @example {
                 *       "effectiveDate": "2027-07-01",
                 *       "reason": "Synthetic business closure.",
                 *       "expectedVersion": 2
                 *     }
                 */
                "application/json": components["schemas"]["CancelPolicyRequest"];
            };
        };
        responses: {
            /** @description Cancellation version and negative refund recorded */
            200: {
                headers: {
                    [name: string]: unknown;
                };
                content: {
                    "application/json": components["schemas"]["PolicyDetail"];
                };
            };
            400: components["responses"]["ValidationError"];
            404: components["responses"]["NotFound"];
            409: components["responses"]["Conflict"];
            500: components["responses"]["InternalError"];
            503: components["responses"]["ServiceUnavailable"];
            default: components["responses"]["OtherError"];
        };
    };
}
