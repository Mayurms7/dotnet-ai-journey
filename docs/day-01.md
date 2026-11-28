# Day 1 – Repo setup and Git workflow

## What I did
- Created the `dotnet-ai-journey` repo with folders: src, tests, python, web, dsa, docs
- Added global.json (pins the .NET SDK version), Directory.Build.props
  (nullable on, warnings as errors), .editorconfig and .gitignore
- Added a PR template and README with a weekly progress log
- Protected `main` with a ruleset: PRs required, no force pushes
- Merged my first PR via squash merge

## What I learned
- Rulesets enforce the PR workflow even when working solo
- Branch per piece of work, not per day; short-lived branches

## Questions / blockers
- (anything that confused you, e.g. rebase vs merge)

## Interview prep
Trunk-based vs GitFlow: 
Trunk-based :-
Trunk-based development means everyone integrates their work into one main branch (the "trunk", usually main) very frequently: at least daily, often several times a day. Branches are tiny and short-lived (hours to a day or two), and main is always kept in a releasable state.

main  ──●──●──●──●──●──●──●──   (always releasable)
         \/  \/  \/  \/
       short branches (hours–1 day)

GitFlow :-
GitFlow uses several long-lived branches: main (production), develop (integration), plus feature/*, release/* and hotfix/* branches. Features can live for weeks and merge into develop, then a release branch is cut, stabilised and merged into both main and develop.
main     ──●───────────────●──────   (releases only)
develop  ──●──●──●──●──●──●──●──
feature    \────────────/            (weeks)
release              \──●──/

For a team deploying weekly I'd choose trunk-based development. Everyone merges small, short-lived branches into main at least daily, so integration problems show up early and merge conflicts stay small. CI runs tests on every PR, which keeps main always releasable, so we can deploy any week without a separate release-stabilisation phase. Unfinished features go behind feature flags. GitFlow adds develop and release branches and double merges, which is overhead we don't need. It makes more sense when you maintain multiple released versions, like installed software.

## Next
Day 2 – DI, interfaces and SOLID in a file processor