# Contributing to The Last Canticle

## Branches and commits

- Name branches `task/the-<number>-<slug>`.
- Use one branch per Linear task, created from the latest `main`.
- Write commit messages in the imperative and include the Linear ID, e.g. `Add dash cooldown (THE-123)`.

## Merging

- Changes reach `main` only through pull requests. Never push directly to `main`, force-push it, or delete it.
- Merge gate, all three required:
  1. Reviewer approval (Gemini/Groq/Marid)
  2. Farouk's play verdict
  3. Zero Unity Console errors
- Farouk merges. AI never merges.

## Linear workflow

Backlog -> In Progress -> In Review -> Done

- Marid closes the issue after the merge and Farouk's confirmation.
- Once an issue is In Progress, do not edit its description unless Farouk grants an exception. Use comments.

## Phase discipline

- Work through phases P0 -> P6 in order. Do not jump ahead.
- Make the smallest diff. Add no unnecessary code.

## Canon checks

- Hell has no water.
- The pilgrim has no face or mouth.
- No pixel art.
- Seamless edge openings only: no mid-room doors, teleporting, or loading.
