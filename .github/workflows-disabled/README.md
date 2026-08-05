# CI workflow — needs to be moved into place

`build.yml` in this folder is the Windows CI build for the solution. It is here
rather than in `.github/workflows/` because the automation that produced this
branch did not have GitHub's `workflows` permission, so it could not push a file
into `.github/workflows/`.

**To enable it, move the file and commit from a normal account:**

```bash
mkdir -p .github/workflows
git mv .github/workflows-disabled/build.yml .github/workflows/build.yml
git rm .github/workflows-disabled/README.md
git commit -m "Enable Windows CI build"
git push
```

The workflow builds `EDGameEngine.sln` on `windows-latest` for Debug and Release
(x64) using the SDK pinned in `global.json`. Since the WinUI 3 migration was
authored without a .NET SDK available, **this build is the first real
verification of the port** — see `MIGRATION.md` for the list of changes that
still need compiler confirmation.
