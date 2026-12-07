# Answers

Write each answer under the block with the same id. Decision first, then reasoning. Do not copy the scenario back; use its figures and constraints.

---

## Q01
*About 200 words.*

The problem is not the database in general, but how the query runs when a customer has more than 200,000 orders. Since nothing changed and nobody deployed, this points to SQL Server having changed the execution plan. The first thing I would do is check the Query Store, which keeps the history of execution plans for each query, and compare the current plan with last week's. If the plan changed, I have the cause. If the Query Store has a good previous plan, I would force it, which takes only minutes. I would also evaluate a composite index on customer_id, created_at DESC and check whether it can be implemented quickly; if not, I would postpone it. I would rule out adding a cache or partitioning the table, as they are not worthwhile for now. I would change the plan if any of these solutions pushed the CPU usage even higher than the current 70%.

---

## Q02
*Write the message itself, 120-200 words.*

Good afternoon (name),

Since 14:10, approximately 1 in 3 documents uploaded by field employees is failing. If this is not fixed, Friday's 17:00 payroll run could be incomplete. Based on what we have reviewed with the team, we believe the system has reached its storage limit, but this has not been confirmed yet.

We are working on two fronts in parallel to resolve the incident. The first is an adjustment we are making ourselves, which could fix the problem today by the end of the afternoon. The second is a capacity increase we have requested from the infrastructure team, which should be ready by tomorrow afternoon. In the worst case, we expect to have it resolved before 17:00 tomorrow.

We will send you an update today, after our first action has been completed. While the issue continues, please inform the affected employees and ask them to retry their uploads.

Thank you,
Andres Torres

---

## Q03
*About 250 words.*

Our team is too small to operate many distributed services, so, given that constraint and the 99.9% availability requirement, the backend structure that best fits this project is a modular monolith. It will have modules with clear boundaries: pricing, documents, orders and partners. Each module has its own schema within a single managed relational database and communicates with the others only through internal interfaces. The pricing rules will live in an isolated module with parameterized rules and extensive automated tests, so that weekly changes are safe and quick to deploy. Documents will be generated in the background, using a queue and a separate worker built from the same codebase but deployed independently. That way, a slow or heavy document generation cannot bring down the APIs or compromise the 99.9% target. An API gateway will sit in front of the architecture to handle per-partner authentication, rate limiting and versioning of the partner contracts, separately from what the SPA consumes. I rule out microservices because of their operational complexity. I give up the ability to scale and deploy each area independently, and to use different technologies per module. I would change this decision if the team grew or if the partners required a different SLA.

---

## Q04
*About 200-250 words.*

The discount calculation is clearly duplicated in both the API and the Angular app. Since the discount rules change twice a month, every change has to be made in both places, which leads to errors; in fact, it caused defects in production last quarter. In my view, this duplicated discount calculation is what hurts the most right now. To solve it, the first step is to extract the discount calculation logic into the API, covered by unit tests, so that each biweekly rule change is made in a single place. In a second phase, the API's 900-line service would be split into layers (Services, Application, Domain and Data Infrastructure), each with its own responsibility. In a third phase, the 1,400-line Angular component would move its HTTP calls into an OrderApiService and its validation into reactive form validators. For now, I would deliberately leave one violation in place: the duplicated validation of required fields in both Angular and the API.

---

## Q05
*About 250 words.*

The story's estimate (34 points) is larger than one sprint, and the current sprint is already underway, so the remaining capacity is below 30 points. The sponsor expects to see "the upload feature", so we need to deliver something real, even if partial. The first thing I would ask the PO is: which documents are mandatory to complete the registration, and what exactly does the sponsor need to see in the review? With that, we define the first slice, as well as the allowed file types and sizes. Since I have about 8 to 13 points available this sprint, I would commit only to the basic upload: the supplier uploads a document, it is validated, the supplier sees it listed with a status such as "Pending review", and gets an error message if the upload fails. Malware scanning would be scheduled for the next sprint, as would the approval workflow, since it requires defining actors and rules that the scenario does not provide.

---

## Q06
*About 200-250 words.*

The API's resources (CPU and memory) are stable, so there is no sign of an infrastructure problem. I would investigate the integration code, reviewing how threads are handled: whether there is a .Result or .Wait(), whether a new HttpClient() is created per request, and whether a timeout exists. During a peak, I would use .NET diagnostic tools such as dotnet-counters to find evidence of where threads are getting blocked. I would also review the telemetry for any clue about the socket errors that are appearing. The first thing I would contain is the partner call, with a short timeout and a circuit breaker: if the partner is slow, we fail fast and return a degraded response. I would also add a feature flag to disable or degrade the integration. For now, I rule out a full rollback, and I rule out scaling up resources, since CPU and memory are not the bottleneck. I would change the plan if the dump does not show threads blocked on the partner call, or if the problem persists with the integration disabled.


---

## Q07
*Write the message itself, 120-200 words.*

Thank you very much for your suggestions. You are right that the state management is slowing us down and that the Angular upgrade has been pending for too long. I agree that we should do it, but not in the next sprint, and not both at the same time. We are three weeks away from the main client delivery. Changing the state library touches almost every screen, and upgrading two major versions brings breaking changes. If we do both together and something fails, we won't know which one caused it, and we would be putting the delivery at risk. Here is my proposal. In this sprint, we will set aside time and effort to try the upgrade in a separate branch and to compare state libraries. In the next sprint, we will start upgrading Angular. Finally, after the main client delivery, we will dedicate more time to migrating the state incrementally, starting with the screens that hurt us the most. None of the work we do in these three weeks should interfere with the main client delivery. Who would like to lead these tasks over the next three weeks? If you see a different order or have other suggestions, we can set up a meeting to discuss it.

---

## Q08
*About 200-250 words.*

The problem here is not the technology but the lack of a single source of truth. The current services were built without a convention and will not scale, so we need to define a structure. Technically, I would choose signal-based stores (NgRx SignalStore), one per domain. An OrdersStore would hold orders as entities, with a single copy of each order. I would also use a FiltersStore or, even better, keep the filters in the URL (query params), which can be shared and survive a page reload. Components read from the store and modify state only through the store's methods; they never keep their own copies. I would give up the strict action and effect log of classic NgRx, and I would rule out continuing with BehaviorSubjects without discipline. I would change this decision if the team grew or another team joined, or if the Angular version did not support signals.

---

## Q09
*About 250-300 words.*

The biggest risk here is that there are no automated tests and the logic lives in about 400 stored procedures, so I would first move the system to the cloud as is and modernize it afterwards. In the first three months, I would build a safety net: smoke tests for the critical flows and the six integrations, an inventory of hidden dependencies such as SQL Agent jobs or linked servers, and a CI/CD pipeline. Between months 3 and 6, I would prepare the environment: the application on App Service for Windows and the database on Azure SQL Managed Instance, which is compatible with the stored procedures. Between months 6 and 8, I would perform the cutover using online data replication, rehearsing it at least twice to make sure we stay within two hours of downtime per quarter. From month 8 to 12, I would apply the strangler fig pattern to the module that causes incidents and changes every month, extracting it with tests; the second module would come later. The point of no return is when the cloud database becomes the primary and starts receiving real writes; from then on, rolling back means reconciling data. To mitigate this, I would keep synchronization back to the on-premises environment for one or two weeks before shutting it down. I rule out a full rewrite or a move to microservices: with no tests, eight developers and 12 months, the risk is too high. I also rule out upgrading to .NET 8 before the move, because combining two major changes multiplies the risk. I would change the plan if the inventory uncovers dependencies that App Service does not support, in which case I would use virtual machines, or if the rehearsals show that the cutover takes longer than two hours.

---

## Q10
*About 200-250 words.*

The usage pattern here is very clear: 95% of reads are the last 50 events for a customer, and the nightly report needs to join the events with the relational customers table. That is why I would choose SQL Server, which the team also knows very well. I would create an events table with the common columns (customer, type, date) and a JSON column for the attributes that vary across the 30 event types. The clustered index would be on customer and date descending, so the query for the last 50 events is a direct, fast seek. Since there are about 20 million events per month, I would partition the table by month so that older data can be compressed or archived without affecting performance. I would run the nightly report on a read replica so it does not affect the application. The cost of Azure SQL for this volume stays within the 2,500 EUR monthly cap. I give up the flexibility of a schema-free model and the ability to easily index any variable attribute. I rule out Cosmos DB because the report's join would require copying data between systems, and the team has no experience with it. I would change the decision if the volume grew exponentially, if we needed to filter by many variable attributes, or if the cost exceeded the budget.

---

## Q11
*About 250-300 words.*

Compliance leads here, because keeping every request and response for seven years is a legal obligation for dispute resolution, but the other concerns are protected through the design. The first thing I would do is confirm with the auditor and the privacy officer what "keep" means exactly: whether the full payload is required, or whether a hash plus the key fields is enough. Assuming the full payload is required, in ASP.NET Core I would create a middleware that captures the request and the response and sends them to an in-memory queue. A background service compresses them and uploads them in batches to Blob Storage. This keeps the write outside the request path, so it does not affect the 300 ms p95 latency, even at peaks of 1,200 requests per second. For cost, Blob Storage with immutable storage and a lifecycle policy that moves data to cool and archive tiers is much cheaper than a logging system. For privacy, personal data would be encrypted with keys stored in Key Vault, with restricted and audited access, and operational logs would store only metadata, never the payloads. I rule out sending the payloads to the general logging pipeline, because that is what doubles the cost and it also spreads personal data everywhere. I would change the decision if the auditor accepted storing only a hash or part of the payload

---

## Q12
*About 250 words.*

In my view, the stakeholders are not asking for things that are as opposed as they seem. The sales director wants speed, and the compliance officer only requires a second approver above 50,000, so below that amount there is room to speed things up. The first thing I would do is ask for data: what percentage of orders are below 50,000, and where the three days are actually being lost, because the 15% of lost deals is an estimate. Then I would bring sales and compliance together to shift the discussion from "approval or no approval" to "reducing the cycle while meeting the rule". The requirements I would write are: orders up to 50,000 that meet low-risk rules are approved automatically; orders above 50,000 require two different approvers, working in parallel, and neither of them can be the person who created the order; approvers receive a notification and can approve from email or their phone, with escalation if they do not respond within a few hours. As non-functional requirements, I would have an immutable audit log of who approved, when and for what amount, a threshold that can be configured without deploying code, and an SLA under which 95% of orders are approved on the same business day. I rule out the checkbox to skip approval, because it removes the compliance control and would be the first thing an audit would find.

---

## Q13
*Write the note itself, 120-200 words.*

Good morning (name),

In the last three releases, we had four integration defects that cost about 120 hours of support, roughly 40 hours per release. With a second partner connected, that risk increases. The proposal is for two developers to spend 80 hours building automated tests that catch these errors before each release. The investment pays for itself in about two releases.

For this reason, I recommend delaying the new partner's onboarding by two weeks. A defect in the new partner's first weeks would affect the relationship from the start and would again consume support hours. If there is a commercial commitment with the partner during those two weeks that I am not aware of, that could change my recommendation.

Thank you very much. I look forward to your reply.

Andres Torres
---

## Q14
*About 200 words.*

I think the first step is to profile, because nobody has done it yet. I would use Chrome DevTools and Angular DevTools during a couple of updates to confirm whether the time is spent recreating the DOM, in the pipe, or in change detection. I would also check whether the WebSocket sends only the changes or all 800 rows every 2 seconds. My main suspect is the *ngFor without trackBy: if each update brings new objects, Angular destroys and recreates all 800 rows every 2 seconds. For Friday's release, I would make small, low-risk changes: add trackBy using the order id, update only the status of the rows that changed instead of replacing the whole list, and, if the pipe is impure, make it pure. I would postpone using OnPush and virtual scrolling, because although they are good improvements, with two developers they require more changes and more testing than we can fit before Friday. I rule out reducing the update frequency without discussing it with the product team. I would change the plan if profiling shows that the problem is in the pipe, if trackBy is not enough, in which case I would bring virtual scrolling forward, or if the WebSocket sends the full list and the backend needs to change

---

## Q15
*About 250 words.*

The principles in tension here are DRY, which was the reason for creating the package, and loose coupling with independent deployment of the services. With 120 methods used by four services, the package has low cohesion and any change affects all of them, as happened with the two-hour outage. What I would do now, in this sprint, is apply semantic versioning to the package so that each service pins its own version and upgrades when it chooses; that alone prevents another forced redeployment. In addition, the pipeline would build all four services against each new version before publishing it, and I would take an inventory of which methods each service uses. Since there is a release in three weeks, I would postpone splitting the package until after that delivery. Then I would move the methods used by a single service into that service, move business logic to the service that owns it, and keep only generic, stable helpers in a small package. What I would not duplicate are business rules that must be the same everywhere; those would go into a versioned package with a clear owner. I would change my approach if the inventory shows that almost all methods are used by all four services and rarely change, if the outage was a deployment process problem rather than a package problem, or if the services are always deployed together.

---

## Q16
*Write the message itself, 120-200 words.*

Good morning (name),

My recommendation is not to make AI coding assistants mandatory for now, but to allow them with clear rules.

The vendor promises 40% faster delivery, but our six-week pilot with six developers does not show that. The developers produced 30% more work, but reviewing that work took 25% more time. It is like a factory that produces more parts while quality control becomes slower: it is not clear that the final product arrives any sooner. In addition, two errors reached production from AI-generated code that nobody reviewed, and the automated tests that protect us from these errors did not increase.

I propose optional use, with the rule that all generated code is reviewed just like any other code. We would measure, over three months, the actual time from when a feature is requested until it reaches the customer. With that data, we can decide whether to extend it to everyone. Making it mandatory today would mean deciding based on the vendor's promise rather than on our own results.

Thank you very much,
Andres Torres
