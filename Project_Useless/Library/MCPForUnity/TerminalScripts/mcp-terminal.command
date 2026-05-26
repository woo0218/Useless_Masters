#!/bin/bash
set -e
clear
/opt/homebrew/bin/uvx --from "mcpforunityserver==9.6.8" mcp-for-unity --transport http --http-url http://127.0.0.1:8080 --project-scoped-tools --pidfile "/Users/jeongwoo/Desktop/개인 프로젝트/현재 진행중/Project_MiniV2/Project_Useless/Library/MCPForUnity/RunState/mcp_http_8080.pid" --unity-instance-token 4a47e640734c4a67801f486fac9c3915
