#!/usr/bin/env bash
# Fast deterministic checks without microphones, installed voice models or an interactive desktop.
set -eu
cd "$(dirname "$0")/.."
groups=(MemoryTests GuardianTests PlanningTests LanguageTests DisciplineTests SceneTests
        CommandTests PlaybackGuardTests SightTests ChatTests ServiceTests DailyTests PublicTests)
filter=""
for group in "${groups[@]}"; do
  filter+="${filter:+|}FullyQualifiedName~Itachi.Tests.$group."
done
# Linux can cross-build Windows targets and exercise the platform-independent logic.
# DPAPI and Windows OCR checks still run in Windows CI.
if [[ "${OS:-}" != Windows_NT ]]; then
  filter="($filter)&FullyQualifiedName!~Secrets_are_encrypted&FullyQualifiedName!~A_file_is_found_from_the_way_it_is_described"
  for test in A_key_is_sent A_failed_key_replacement A_key_is_never_sent Refusals_are_explained Private_work_goes_online; do
    filter+="&FullyQualifiedName!~$test"
  done
fi
exec ./test.sh -c Release -p:EnableWindowsTargeting=true --filter "$filter" "$@"
