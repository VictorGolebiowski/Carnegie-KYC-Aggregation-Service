REFLECTION

## Main technical choices
- Controllers + DI: I chose this instead of minimal-API for example. I feel that it's more fitting because it's more readable and the dependencies are clearer. However, minimal-APIs are more compact.

- EF Core + SQLite: It meets the requirements of persistence that can handle a restart. It is also easy to setup and does not need any extra infrastructure. A heavier DB is not necessary for this particular task.

- Save the final aggregated data: So that subsequent requests are quicker since it does not need to retrieve and map the data from the external API.

- Polly + Retry-After: To manage the 429 response correctly from the external API and wait the time that's set in the header before doing a retry.

## Trade-offs and assumptions
- Simplicity instead of advanced architecture: I prioritized a solution that is easy to explain and understand, instead of making it more complex with more layers, patterns etc, which I felt is not needed for this task.

- Preferred phone and email: I assumed that there is a preferred contact (as shown in the testdata). If there isn't any, then it's possible to either pick the first or return null.

- Partial failure: If one of the three external calls fails, I treat it as a failure to fetch the customer. An alternative would be to save whatever data was successfully retrieved.

## Why I unit-tested this module
- I chose the aggregate and mapping logic because that's where the actual rules are. For example how tax_country and income is fetched, how preferred email/phone number is chosen and how the fields are mapped. It is this part that makes this a service, not a proxy where requests would be forwarded to the external API and return the response as it is. 

## What I would improve with more time
- Better management of partial failure, for example if only the KYC-request fails, but personal and contact data is retrieved.

- In a real world service in production: I would use a real database (SQL Server), better resilience (circuit breaker), observability, setup a clear cache strategy (for example with redis).

- More tests: For example for error scenarios.

## Topics I’d like to discuss in the interview

- What are your thoughts regarding the balance between simplicity and a more robust architecture in similar services.

- How do you manage external APIs that do have rate limits and tend to be unstable.

- How do you view persistence and caching in similar services? 

- What do you value most in these types of code assignments? 