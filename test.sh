#!/usr/bin/env bash
# Preserve the test runner's exit status, including restore and build failures.
set -eu
cd "$(dirname "$0")/tests/Itachi.Tests"
exec dotnet test --nologo --verbosity quiet -m:1 "$@"
