# Justfile for MSI MPG 491CQP Control
#
# Run `just` to see available targets, or `just <target>` to run one.

set shell := ["bash", "-cu"]

alias fmt := format
alias f := format
alias chk := check
alias c := check
alias t := test

# Default target: show help
_default:
    @just --list

_requires-cargo:
    @command -v cargo >/dev/null || { echo "error: cargo not found"; exit 1; }

_requires-taplo:
    @command -v taplo >/dev/null || { echo "error: taplo not found (install: cargo install taplo-cli)"; exit 1; }

_requires-markdownlint:
    @command -v markdownlint >/dev/null || { echo "error: markdownlint not found (install: npm install -g markdownlint-cli)"; exit 1; }

_requires-shellcheck:
    @command -v shellcheck >/dev/null || { echo "error: shellcheck not found (install: brew install shellcheck)"; exit 1; }

# Run all checks (lint/validate, no modifications)
check: check-rust check-toml check-markdown check-shell

# Check Rust code (clippy + format check)
check-rust: _requires-cargo
    cargo clippy --all-targets --all-features -- -D warnings
    cargo fmt --all -- --check

# Check TOML files
check-toml: _requires-taplo
    taplo check
    taplo fmt --check

# Check Markdown files
check-markdown: _requires-markdownlint
    markdownlint '**/*.md'

# Check shell scripts
check-shell: _requires-shellcheck
    shellcheck --severity=warning --exclude=SC1072,SC1073 scripts/shell/*.sh

# Run all tests
test: _requires-cargo
    cargo test --all

# Format all code (modifies files)
format: _requires-cargo _requires-taplo
    cargo fmt --all
    taplo fmt
