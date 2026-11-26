# NexBank API project

`NexBank.Api` is included in `NexBank.slnx` alongside the Web Forms, Common, BLL, and DAL projects. Its controller source is available in the solution, and its project references point to the shared business and data layers.

The project currently builds an API class library containing Web API controllers. It is not configured as a separately hosted HTTP application, so adding it to the solution does not by itself publish `/api/*` routes. Hosting those controllers requires a Web API host and a production authentication implementation. The controller's development header/token behavior must not be exposed on a public deployment.
