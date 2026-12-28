# LiveKit ASP.NET Core Server SDK

A C# client for LiveKit's server API, published to NuGet as two packages that always share a version.

| Package | What it holds |
| --- | --- |
| `LiveKit.AspNetCore.ServerSdk.Abstractions` | The interfaces, the token grants, the webhook event names, and the types generated from the protos |
| `LiveKit.AspNetCore.ServerSdk` | The implementations, the token builder and `AddLiveKit` |

The one decision everything else follows from: [livekit/protocol](https://github.com/livekit/protocol) defines the API, and this SDK mirrors the release pinned in the `livekit-protocol` submodule. An RPC, a grant or a webhook event is here because it is there, and it goes when it goes there. Every call is Twirp, JSON over HTTP, so a service that upstream moves to gRPC or out of the public protocol leaves this SDK too.

## A note from the maintainer

I like ambitious ideas, simple systems, and software that feels obvious. Do not preserve complexity just because it already exists. Do not introduce machinery because it looks architecturally impressive. Understand the real constraint, then fight for the smallest model that makes the correct behavior unsurprising.

Channel both "measure twice, cut once" and "yagni". Fight scope creep. Try to honor the dev's intent in both a minimal and realistic fashion.

The rest of this document helps you make changes effectively. Think of it as good defaults rather than hard rules, with one exception: the hazards below are not negotiable. The developer's preferences override everything else here.

## The ways to do real harm

1. **Publishing.** Creating a GitHub release publishes both packages to NuGet, where a version can never be replaced. Never create a release, push a tag or run the publish workflow unless I ask.
2. **Breaking the people who installed it.** Removing or renaming anything public in the hand-written code is a major version. Do it because upstream did or because I asked, never to tidy up.
3. **Editing what is generated.** The build writes `src/LiveKit.AspNetCore.ServerSdk.Abstractions/Proto/` from `livekit-protocol/`. Never edit either by hand. What gets generated is decided in the Abstractions `.csproj`.
4. **Leaking something private.** This repository is public. Never name my other projects, my employer, a server or a local path in code, docs, commits, pull requests or release notes.

## Updating the protocol

This is most of the work here. Use the [`update-protocol`](.agents/skills/update-protocol/SKILL.md) skill, even for a patch release. It is not a version bump: each release can bring files to include or exclude, services to add or drop, and grants that no proto mentions.

## Hit every surface

The most common defect is a change that works in one place and is missing everywhere else. Before calling work done, walk this list and note which entries applied:

- **A service or an RPC.** Its interface, its class, `AddLiveKit` and a test. `RpcCoverageTests` fails until the first three match the protos exactly. It cannot see `AddLiveKit`'s doc comment, the lists of services in the readme and the docs, or which room the token is for.
- **A grant or a claim.** Its class, both overloads on `ILiveKitTokenBuilder`, `LiveKitClaims`, `LiveKitTokenBuilder` and a test. `CreateServerToken` gets it only if a service here needs it.
- **A webhook event.** Its constant, and a test that parses a payload.
- **The readme.** `README.md` ships inside both packages, and `docfx/index.md` repeats it with links and the protocol's version. Change both.
- **The version.** It is in both `.csproj` files.

## Verifying

```sh
git submodule update --init   # a new worktree starts without it
dotnet build LiveKit.sln
dotnet test LiveKit.sln
dotnet format LiveKit.sln --verify-no-changes
```

- A build that passes proves little. It passes with RPCs missing, and with generated code that throws the first time it is used. Run the tests.
- The build regenerates `Proto/`. The first time a proto file appears, build twice: the first build writes the C# too late to compile it. Then commit what changed there, since CI fails when it does not match the protos.
- A bug fix starts with a failing test. `MockHttpMessageHandler` stands in for the server.
- Nothing here talks to a real LiveKit server. Say so when that leaves something unproven.

## Pull requests

- Open or merge one only when I ask. Work on a branch.
- Write the description from [the template](.github/pull_request_template.md), within its word budget.
- `main` takes only squash merges, and the title with its number becomes the commit. So the title is a plain imperative sentence, like `Update livekit protocol to 1.53.2`. Commits have no `Co-Authored-By` trailer.
- GitHub takes a merge, or any push to `main`, only when CI has passed on that commit and the branch is up to date.

## Releases

Only when I ask, and once the pull request that bumps the version is on `main`.

- **Major** when something public in the hand-written code is removed or renamed. Otherwise **minor** or **patch**, whichever part of the protocol's version moved. Types and fields that only the generated code loses do not make a major, but name them in the pull request.
- Create it with `gh release create vX.Y.Z --target main --title vX.Y.Z --notes-file <file>`. The notes are one line, `- Update livekit/protocol [vA.B.C](https://github.com/livekit/protocol/tree/vA.B.C)`, then one for each breaking change.
- That runs `publish.yml`, and the docs follow once it succeeds. Watch both, then check that NuGet lists the version for both packages.
- If publishing fails, merge a fix and run `gh workflow run publish.yml`. It skips a package that already went out, so leave the release and its tag alone.
- Never rename `publish.yml`. NuGet trusts that file by name, and nothing else can publish.

## Documentation

- Every public member has an XML doc comment. They ship in the packages and are the API reference on the docs site. Say what the caller needs, not what the code does.
- Most changes need nothing in this file. Add a line only for what a maintainer would get wrong without it and could not learn by reading the code. When something here stops being true, rewrite it where it stands.

## Taste

- **Consistency over novelty.** Find the closest service, grant or test and mirror it. Say where you diverged and why.
- **As simple as possible.** Services are thin: one method per RPC, taking and returning the generated types. No helpers, validation or models of our own on top.
- **Both packages target `netstandard2.0`.** A newer API needs a reason, and never a second target.
- **Carry removals all the way.** Tests, docs and grants that only the old thing needed go with it.
- **Default to no comment.** Write one only for what the code cannot show, such as an upstream quirk.
- **Weigh tradeoffs out loud.** Do not agree by default. If a rule here fights the task, say so and get my sign-off before breaking it.
