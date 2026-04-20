# CLAUDE.md

- The HTML article must be written in English. No CSS — plain HTML only.
- The article must include the COMPLETE, verbatim source code of the demo .cs file (the entire file, not just excerpts). Place it in a single <pre><code> block under a "Full Example" heading before the reference link.
- Each demo example must be in its own separate file.
- All responses must be in English.
- in project, must be  relevent code
- The demo code examples must be COMPLETELY DIFFERENT from the official docs examples. Do NOT copy, adapt, or lightly modify the docs code. Invent an entirely new scenario, domain, and variable names that illustrate the same concept in a fresh context (e.g. if docs show a weather agent, use an e-commerce, HR, banking, or any other unrelated domain).
- Write articles with simple examples, write the code, and add this instruction to CLAUDE.md at the same time.
- The demo code must always be called from Program.cs. Each demo must have a static RunAsync() method and Program.cs must invoke it.
- Each lesson topic (article + slides) must be placed in its own folder under `lessons/` (e.g. `lessons/generative-ai-what-is/`).
- Article and slides must be separate HTML files: `article.html` and `slides.html`.
- Use Microsoft Docs MCP to fetch reference content when writing articles and slides.
- After writing or modifying any .cs code, the project MUST be built (`dotnet build`). The build MUST succeed with no errors before proceeding. If the build fails, fix all errors and rebuild until it passes.
