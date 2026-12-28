---
name: update-protocol
description: Move the SDK to a newer livekit/protocol release and decide what to add, include, exclude or drop. Use when the user asks to update the protocol, bump LiveKit, sync with upstream, or see what a new release would change.
---

# Update the protocol

Bring the SDK to a newer release of livekit/protocol, up to a branch that is
ready to push. Moving the submodule is the easy part. The work is deciding what
each upstream change means here.

## 1. Read what changed

```sh
git submodule update --init
git -C livekit-protocol fetch --tags
git -C livekit-protocol describe --tags --match 'v*'                    # FROM
git -C livekit-protocol tag -l 'v*' | awk '!/-/' | sort -V | tail -1    # TO
```

Take the newest stable tag unless the user names one. If there is nothing newer,
say so and stop.

Before touching any code, read all of:

- `CHANGELOG.md` at `TO`, every version after `FROM`. It gives the reasons, such
  as a service that moved or one that only LiveKit Cloud runs.
- `git -C livekit-protocol diff FROM TO -- protobufs auth webhook`. Grants and
  webhook events are only in the Go code, so the protos never show them.

## 2. Decide

Give every upstream change one of these answers. For anything the table does not
cover, find how a past update handled it with
`git log -p --grep protocol -- src ':(exclude,glob)src/*/Proto/**'`.

| Upstream | Here |
| --- | --- |
| A new `livekit_*.proto`, at the top or in `agent/` | Included already, by the globs in the Abstractions `.csproj` |
| A proto in another folder that an included one now imports | Include it with its own `<Protobuf>` item, as `logger/options.proto` is |
| A proto that nothing included imports: `rpc/`, `infra/`, `roomrpc/`, `cloud_replay.proto` | Leave it out. LiveKit's servers use these among themselves |
| Two protos that generate the same C# name | See [Collisions](#collisions) |
| A new service in an included proto | Add it on every surface in `AGENTS.md` |
| A new RPC | Add the method |
| An RPC or a service that is gone, or moved to gRPC | Remove ours everywhere, even if its message types are still generated. Major version |
| A renamed RPC | Remove the old method and add the new one. Major version |
| One marked deprecated | Keep it, with `[Obsolete]` naming the replacement |
| A new grant, grant field or claim | Mirror it |
| A grant field that is gone | Remove it. Major version |
| A new webhook event | Mirror it |
| Messages and fields only | Nothing by hand. Name in the report the ones users will want, and the ones that are gone |

For a new RPC or service, also look at how
[server-sdk-go](https://github.com/livekit/server-sdk-go) calls it. It shows what
no proto says: which grants the token needs, which room it is for, and whether
the service has a host of its own, as Cloud Agent does. If `CreateServerToken`
does not grant what it needs, the call is refused at runtime and no test here
notices.

### Collisions

Every proto shares the C# namespace `LiveKit.Proto`, so two of them can generate
the same type. Two files with the same name collide as well, since `options.proto`
becomes `OptionsReflection` whatever its folder. That one compiles, then throws
when the types load.

- If nothing included imports the file, exclude it in the `.csproj`, and say why
  in the comment there.
- If something does, compile everything against a copy in `obj/` with its own C#
  namespace, as the `.csproj` does for `exposure/options.proto`. Never edit the
  submodule.
- Try each exclusion and each copy again. Upstream may have fixed it, and then it
  goes, with its comment.

## 3. Apply it

1. On a branch, check out `TO` in `livekit-protocol`, then build twice.
2. Delete generated files whose proto is gone. The build never does.
3. Make the changes you decided on. `RpcCoverageTests` lists each RPC that is
   missing here, and each of ours that upstream no longer has.
4. Compare all of `auth/grants.go` and the event names in `webhook/` with ours,
   not only their diff. A grant missed by an earlier update shows up only this way.
5. Set the protocol's version in `docfx/index.md`.
6. Verify as `AGENTS.md` says. Every test has to run, not only the new ones.

## 4. Commit, report and stop

Pick the version by the rule under Releases in `AGENTS.md`, and make two commits:
`Update livekit protocol to A.B.C`, with everything it needed, then
`Bump version to X.Y.Z`.

Do not push. Report, in this order:

- The two versions, and why it is a major, a minor or a patch.
- What was added, what was dropped, and what breaks for someone upgrading.
- What you left out or excluded, and why.
- New fields worth knowing about, in a few lines.
- What you could not check, and anything you want decided.

Then wait. The pull request, the merge and the release each need a go-ahead.
