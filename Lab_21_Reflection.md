B1.If a write-enabled variant of my EnrollmentCountTool (such as EnrollStudentTool) had direct write access to ITI_StudentPortalDB_EF, the essential guardrail I would enforce is a human-in-the-loop approval workflow using a pending changes queue. An autonomous tool could easily bypass prerequisite rules, exceed course seats, or introduce duplicate records due to ambiguous user prompts or prompt injection. Staging enrollment requests for admin approval ensures strict schema validation and auditability before executing any SQL INSERT or DELETE statements.

B2.1)ITI_StudentPortalDB_EF SQL Server Database — Relational database built ER diagram with primary/foreign keys, unique constraints, and schema tables
2)StudentPortalWeb ASP.NET Core App — Full-stack MVC and Razor Pages web application with EF Core , dependency injection, and CRUD controllers.
3)StudentPortalAI RAG Pipeline — C# retrieval engine vectorizing database entities to ground chat responses in real private context
4)SimpleAgent Tool Router — C# decision engine parsing user prompts with keyword rules to invoke structured database tools
