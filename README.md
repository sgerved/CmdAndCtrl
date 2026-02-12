# CmdAndCtrl — Minimal Command & Control (POC)

CmdAndCtrl is a tiny, educational proof‑of‑concept that demonstrates a TCP command‑and‑control flow split into two independent .NET console apps:
- CmdAndCtrl.Server — accepts a single client connection, lets you type commands, and prints the client’s response
- CmdAndCtrl.Client — connects to the server, receives a command, executes it on the OS shell, and streams the output back

This is intentionally minimal and unsafe by design so it’s easy to read and extend. Do not use it on untrusted networks or for anything other than learning and controlled demos.

## ⚠️ Security notice
- No authentication, authorization, or encryption
- Executes arbitrary commands received over TCP
- Text framing protocol is simplistic and not binary‑safe
Use only in isolated, controlled environments.

---

## Project structure
```
CmdAndCtrl/
├─ CmdAndCtrl.Server/         # TCP server console app
├─ CmdAndCtrl.Client/         # TCP client console app + config
├─ CmdAndCtrl.Tests/          # xUnit tests
└─ CmdAndCtrl.sln             # Solution with all projects
```

## Requirements
- .NET SDK 10.0 (C# 14) or newer
- Windows, macOS, or Linux

Verify your SDK:
```powershell
 dotnet --info
```

## Build
```powershell
# From repository root
 dotnet build
```

## Run
### Start the Server
```powershell
# Default port is 8080 when omitted
 dotnet run --project CmdAndCtrl.Server -- 8080
```
Then type a command (e.g., `echo hello`, `whoami`, `dir`/`ls`) and press Enter.
Type `exit` to disconnect the current client.

### Start the Client
The client reads its default target from `CmdAndCtrl.Client/appsettings.json` and allows CLI overrides.

- Using config (no arguments):
```powershell
 dotnet run --project CmdAndCtrl.Client --
```

- Overriding via CLI:
```powershell
 dotnet run --project CmdAndCtrl.Client -- 127.0.0.1 8080
```

### Client configuration
`CmdAndCtrl.Client/appsettings.json`:
```json
{
  "Server": {
    "Ip": "127.0.0.1",
    "Port": 8080
  }
}
```
CLI arguments (if provided) take precedence over these values.

## Simple line‑based protocol
The protocol is intentionally straightforward:
1. Server writes one line containing the command to execute
2. Client replies the response framed as lines:
   - `START_RESPONSE`
   - Zero or more lines of command output (stdout/stderr merged)
   - `END_RESPONSE`

Example interaction:
```
Server ->   echo hello
Client ->   START_RESPONSE
Client ->   hello
Client ->   END_RESPONSE
```

## Tests
```powershell
 dotnet test
```
The included test spins up a minimal listener, runs the client once, and verifies the framed response contains the expected output.

## Troubleshooting
- Port already in use: choose a different port (`dotnet run --project CmdAndCtrl.Server -- 9000`).
- No output from client: ensure firewall permits localhost TCP or that client IP/port match your server.
- Windows vs. Unix commands: prefer portable commands like `echo hello`; platform‑specific ones may differ.

## Ideas for extension
- Add TLS and mutual authentication
- Introduce a proper binary/length‑prefixed framing protocol
- Support multiple concurrent clients with per‑client tasks
- Add structured messages (JSON or protobuf) and message types (exec, upload, heartbeat)
- Implement logging and audit trails

## Credits
Crafted with curiosity by JetBrains’ Junie and Steffen — because two humans and one helpful AI walk into a repo, and only the README comes out prettier.

## License
This repository is provided for educational purposes. Add your preferred open‑source license file if you plan to distribute or modify it.
