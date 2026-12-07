# Answers

Write each answer under the block with the same id. Decision first, then reasoning. Do not copy the scenario back; use its figures and constraints.

---

## Q01
*About 200 words.*

It looks like the focus should be mainly on the database, but we would work on two fronts: check the db traces for this query and  the screen to see if it is using pagination and properly filtering. In the database, after reviewing the execution plan for the main query, we should decide if a new index is needed in order to cover the fields used in the screen (customer_id, status, created_at). It can improve the query performance avoiding a possible full table scan or index seek by customer_id (it depends on the execution plan results) that can affect customers with a high volume of orders.  
In the frontend we should analyze the product alignments and if feasible, estimate the effort of implementing the pagination in the screen. We can keep this task in the backlog and define its priority for next sprints.  
This plan can change if the frontend analysis finds an error in the way the filter is applied. For example, the screen has a pagination but is calculated in the client not in the backend.


---

## Q02
*Write the message itself, 120-200 words.*

A critical service related to document uploads has been failing for 35% of uploads since 14:10 today. It impacts the payroll process scheduled for next Friday at 17:00 and a considerable amount of employees could be affected due to missing documents.  
Our team is working on the hypothesis that it is related to a storage quota but it has not been confirmed yet. I can verify  and make a change on the configuration within the next hour and see if the issue is solved, however the service recovery is not fully guaranteed after it. In the meanwhile, the infrastructure team can start processing a capacity request that typically takes one business day but due to the impact of the issue maybe a prioritization is needed.  
Additionally, if the payroll process is at risk due to the delay,  we can explore other alternatives, like enabling an authorized channel to receive documents and process them in parallel while the capacity request is addressed.  
In an hour, I will send an update with the current status, the results of the configuration changes, and more details about the possible cause according to our findings, to help determine the next steps.


---

## Q03
*About 250 words.*

For the backend, I would choose a domain-driven service architecture and evaluate whether it’s worth moving to microservices or keeping it as a modular monolith (not a standard monolith).  
For the BFF and the SPA, each functional area will have its own service and business context, so that we can also distribute and prioritize tasks among the development team based on the frequency of changes (weekly–monthly).  
Integration services are deployed independently and will feature multi-zone replicas, horizontal auto-scaling, and load balancing for both application services and databases to meet the 99.9% service levels established with our partners. We would establish resilience strategies such as timeouts, retries with exponential backoff, circuit breakers, distributed caching, etc., to prevent the propagation of errors and ensure service availability. Resources such as databases would have replication schemes and automatic failover. We would define monitoring, measurement, and troubleshooting strategies with our partners; each partner monitors the health of every API it uses.  
I would discard using a monolithic architecture, as it hinders deployments, the separation of responsibilities, and the availability of third-party integration services.


---

## Q04
*About 200-250 words.*

Since in the current situation frequent rule changes can cause production errors that are costly for the business, we would start by reviewing the management of these discount rules.  
In the current design, separation of concerns is a major pain point, both components handle too many responsibilities and hinder maintainability (sending emails, validations, external service calls, EF). More importantly, I would delegate the management of discount calculations to the backend instead of keeping it duplicated; this duplication increases the possibility of errors and discrepancies between calculations, especially when rules change, and it is also redundant.  
Initially, I would deliberately leave maintainability improvements for later (technical debt) and focus on having the team resolve the discount rule change issues, as they directly impact system users and business stability. Then, I would establish a plan and analyze priorities to include the associated improvements in both components, separating each one's responsibilities into smaller components specialized in each action: sending emails, external API calls, EF, and data access.  
Something that could make these priorities change is if we find that, in addition to discount calculation errors, calls to external HTTP services or sending emails cause user-facing delays or failures; this could drive us to prioritize decoupling these components. In any case, we must maintain monitoring over these elements.


---

## Q05
*About 250 words.*

I would start by asking the PO what the minimum demonstrable outcome is and whether it is expected to be ready only for review or for production release; this defines the implementation priorities. Some features, such as file type and size validations, or prompting the user to retry in case of failure, are basic and quick to implement and can be committed to for the sprint, while others like malware scanning and the approval workflow require more effort, in addition to being important for security and consistency.  
I would also define with the PO whether the document approval workflow is simple or requires multiple reviews/approvals; if the workflow is more complex, it can also impact the current sprint's scope, and we would need to analyze whether we have enough capacity to include it or if we simulate it with a mock for the review and implement it in the next sprint. Similarly, with malware scanning, if it is only for the review, we can simulate it in the current sprint and carry out the full implementation in the next one.  
The acceptance criteria that would clearly remain for the current sprint would be:  
- The user can upload their documents in PDF, DOCX, or XLSX format.
- The system allows processing files of up to 5 MB.
- When starting a file upload, the system must display a progress bar; if the upload fails, it must display a message indicating the error; if the upload succeeds, it must display a success message to the user.


---

## Q06
*About 200-250 words.*

Initially, I would analyze the logs and how the service's threads are managed together with the team. This would help us understand the relationship between connection pool management, the types of exceptions being generated, and the state of the sockets, whether it is related to a lack of resources or even something in the responsiveness of the partner's service.  
We must implement a containment mechanism that ensures service continuity while a root-cause solution is found. We can review timeout limits, concurrent call handling, and the partner API's restrictions, and even evaluate whether temporarily disabling the call to the partner's service does not affect regulatory compliance, because if it does not, we can decouple these calls while always keeping the regulation intact.  
If the call to the partner is the primary culprit behind the errors and is mandatory due to the regulatory change, this would also require us to act differently, for example, by establishing an urgent joint working mechanism with the partner so they improve their response times for the volume we handle.  
If the saturation is in our services and the partner's API supports it, we could then temporarily scale up the instances of our service during peak hours (from 3 to 5 or 6, depending on the impact we find). This would give us a bit more capacity during peaks while we find a root-cause solution in our service.


---

## Q07
*Write the message itself, 120-200 words.*

Since we are only 3 weeks away from delivery, introducing a change of this type at this point could put the delivery at risk. I acknowledge that managing state is not easy with the current version, but unless we have something that compromises security or represents a release blocker, I prefer that we analyze and evaluate this upgrade for an upcoming sprint, after delivery.  
We need to review the framework versions, which breaking changes exist and affect us, and how state management would improve by replacing the library. Additionally, we must identify which flows are the most difficult to maintain with the current versions.  
This would help us better define a work plan without compromising the delivery agreed upon with the business.


---

## Q08
*About 200-250 words.*

Shared components such as selected filters, the active order, and the notification counter should be managed in a state service accessible across the entire application, especially considering future work on screens that may also share these components. To avoid displaying stale data, we could opt to use signals to expose read-only state and, if necessary, use computed for derived data.  
Regarding the team, especially the Junior developer, what we would do is give them a study plan to reinforce concepts related to state management and design patterns they can apply on the frontend, and support them by showing examples, helping them with the design aspect, and having them carry out the implementation.


---

## Q09
*About 250-300 words.*

We would start with an inventory of the current platform's modules, which allows us to establish an overall project scope and produce better estimates and planning. We can apply a work strategy based on functional modules, initially converting the monolith into modular monoliths and then progressively converting each functional module into microservices.  
With the inventory, we can perform an impact analysis of each module and establish criteria such as business impact and value, complexity, dependencies, and frequency of changes to create a module migration prioritization matrix, starting initially by creating a baseline upon which we can begin migrating components according to the established prioritization. For example, we could start by giving higher relevance to the modules that generate the most incidents, as long as they provide high value to the business.  
As general guidelines, we can establish the implementation of automated tests as a requirement before approving a module or service. This helps us ensure that the changes we make do not affect existing scenarios and detect issues early. I would also include service facades to progressively migrate backend services without changing the entire frontend and internally route requests from the existing application; this would allow progressive deployments combining features from the monolith with the new services. Using a more recent LTS version of .NET, and an Angular frontend.  
By framing a project of this scale in an organized manner and assigning components by functional area or business domain to our team, we can delegate responsibilities better, work in parallel, and increase the chances of showing early wins to the business instead of taking a full year to show results at the end. In addition, this approach allows for early course correction, which decreases the risk of severe impacts on the schedule.  
I would rule out simply moving the monolith to a cloud provider; it would be like moving the problems to the cloud.  
If the most problematic modules are not the most impactful in terms of added value to the business, then I would leave them at a lower priority; this would change the plan slightly.


---

## Q10
*About 200-250 words.*

One alternative here could be to have a hybrid model where events are stored in Cosmos DB, especially each customer's most recent events so they are quickly available for querying, as this type of database is characterized by strong read performance. Additionally, it is important to highlight that the events contain many different types, which means we have structures that can be dynamic and vary from one type to another. This makes it a great candidate to be handled through a NoSQL database.  
We could maintain the historical synchronization mechanism in SQL Server so as not to lose the history, and in case we need information for a specific customer beyond the last 50 events, we could implement paginated loading for this data. The service would decide which source to retrieve the information from based on the number of events requested.  
We must take Cosmos DB's pricing model into account to establish an accurate estimate aligned with the data volumes projected to be handled monthly, including key moments such as peak hours and other factors that could affect our monthly budget, seeking a balance and understanding how to scale and keep the system stable.  
It is not just about evaluating a given budget, which is very important, but we must also measure the impact this change would have on the user experience, which can also be measured as part of the project's success criteria.  
I would change the decision if the total cost exceeds the limit and SQL Server can sustain both the reporting and the routine query latency.


---

## Q11
*About 250-300 words.*

Here, we need to review with both Audit and Privacy whether the original messages must be retained with all of that information, or if having a subset of this data is enough. Audit states that the entire payload is required, but we can look for a negotiated compromise between both areas. We could also propose alternatives such as encrypting the payload to store it compressed in a database.  
On the other hand, it should be highlighted that auditing must not affect the service's availability and response time in its normal operation. That is, we must not degrade the service's performance just by including extra processing for auditing. Therefore, I would recommend having an asynchronous mechanism to process auditing. For each record processed in the service, it would be sent, for example, to a dedicated processing queue for auditing. With this, we would then have a complementary service working on that queue, performing the defined transformation and saving it to the database. In this way, we could theoretically strike a balance between both areas, avoid affecting the service's performance, and at the same time not necessarily have to duplicate the level of logging done in the system.  
Here, I would completely rule out writing audit logs synchronously. Because given the type of payload it handles, it can affect the API's response times.


---

## Q12
*About 250 words.*

Both concerns are important, both for Sales, due to the percentage of leads lost because of these delays, and for Compliance, since there is a risk of letting purchase orders above the allowed thresholds pass without proper review, which can cause issues in the order workflow. I would hold an analysis meeting with them, including the PO, to review the rules and the impact of the delays, identify the critical bottlenecks and what causes them, and establish mechanisms to streamline this process rather than eliminating it.  
We could prioritize orders, send organized and prioritized orders with reminders to the second approver, and provide them with mechanisms to carry out the review more effectively.  
I would create a functional requirement stating that orders over 50,000 must be approved by a second approver. As non-functional requirements, I would definitely establish target turnaround times for completing that approval cycle, defining a reasonable maximum approval time of between 1 and 3 days with both areas, and log who performed the approval, when they did it, and when they received the request.  
Also establishing rules that allow changing priority, which could be based on amounts, for example. Likewise, reminding them of all pending orders that are close to reaching the maximum stipulated time.  
I would rule out the PO's alternative of adding a checkbox so that the user creating the order decides whether or not that order gets reviewed.


---

## Q13
*Write the note itself, 120-200 words.*

Dear Vice President of Operations.  
Given that the integrations we have recently completed with the other three partners have required 120 hours of support due to integration defects, I would like to recommend delaying the onboarding of the new partner's integration by two weeks while our team implements controls through automated tests, which requires approximately 80 hours of work.  
This would reduce the risk of defects occurring when integrating with other partners, and it would also apply to future integrations.  
I am unaware of the commercial or regulatory impact generated by changing the release date, but I wanted to let you know that going live in the current state could carry risks of delays due to possible defects during onboarding.


---

## Q14
*About 200 words.*

Here, we can start by reviewing the current code using Angular DevTools and the browser's Performance panel. With this, we can first identify the specific points where the delays are occurring, whether this is related to the pipe's execution time, rendering, or even backend response times.  
On the other hand, instead of using ngFor without trackBy, I would start using trackBy, for example, trackBy with order_id, and use a function that allows us to know if there is a change for that particular order. That way, Angular focuses on updating only the items in the list that have changed.  
On the other hand, I also think it makes sense to review whether it is necessary to display all 800 orders in one shot, or if we can use a pagination strategy or scroll-based loading in lazy-loading mode so that information is loaded as the user views it. These strategies allow processing a smaller amount of data on screen, focused on what the user is actually viewing at that moment. Thus, updates can be much faster, and this also entails joint work between the backend and the frontend.


---

## Q15
*About 250 words.*

In projects of this type, similar decisions are often made to avoid code duplication and help maintainability, but as features and dependent components grow, the risk of affecting other aspects, such as ease of deployments, increases. We must find a balance between avoiding duplication and keeping services decoupled and available.  
I would first investigate what is inside that shared library, look at which items belong to different domains, and consider a possible reclassification of functions. It could be split into slightly smaller components. We should review whether some functions we originally thought would be common or shared across different components actually ended up being specific to a single service. In that case, we could help reclassify and move the service-specific functions to where they belong, which would also reduce dependency on this library.  
We need to keep in mind that we have a release scheduled in three weeks. Therefore, we should not focus on changing the entire library in this sprint, but rather maintain a progressive change strategy, prioritizing decoupling, for example, reviewing the issues that occurred when deploying previous versions, and seeing how in some cases we could implement versioning within certain helpers to maintain backward compatibility, allowing us to carry out partial deployments that include only the services actually affected.  
It is worth highlighting that maintainability generally affects the internal team, whereas availability directly impacts the end user. That is why we must manage the situation while minimizing the impact on the end user as much as possible. We can coordinate the changes for the internal team so that the impact on the business is minimal.


---

## Q16
*Write the message itself, 120-200 words.*

We have been working on a six-week pilot using AI coding assistants, achieving a 30% increase in pull requests, while also taking 25% longer to review them. Additionally, two defects were found associated with generated code that was not reviewed and lacked expanded test coverage.  
I believe we should expand the pilot to other development teams across different areas before making a decision to mandate it for all teams. As part of these pilots, we could not only establish a productivity level, but also review different methodologies to improve the development process itself, including better review and testing mechanisms that could ultimately help us reach a higher level of productivity. However, I want to clarify that simply using AI coding assistants does not guarantee the 40% productivity increase promised by the vendor, as they use general benchmarks that do not always apply equally to every business.

