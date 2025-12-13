# Justfile for MSI MPG 491CQP Control
#
# Run `just` to see available targets, or `just <target>` to run one.

set shell := ["bash", "-cu"]

# Default target: show help
default:
    @just --list

# Check all required tools are installed
requires:
    @command -v cargo >/dev/null || { echo "error: cargo not found"; exit 1; }
    @command -v taplo >/dev/null || { echo "error: taplo not found (install: cargo install taplo-cli)"; exit 1; }
    @command -v markdownlint >/dev/null || { echo "error: markdownlint not found (install: npm install -g markdownlint-cli)"; exit 1; }
    @command -v shellcheck >/dev/null || { echo "error: shellcheck not found (install: brew install shellcheck)"; exit 1; }
    @echo "All required tools are installed"

# Run all checks (lint/validate, no modifications)
check: check-rust check-toml check-md check-sh

# Check Rust code (clippy + format check)
check-rust:
    cargo clippy --all-targets --all-features -- -D warnings
    cargo fmt --all -- --check

# Check TOML files
check-toml:
    taplo check
    taplo fmt --check

# Check Markdown files
check-md:
    markdownlint '**/*.md'

# Check shell scripts
check-sh:
    shellcheck --severity=warning --exclude=SC1072,SC1073 scripts/shell/*.sh

# Run all tests
test:
    cargo test --all

# Format all code (modifies files)
fmt:
    cargo fmt --all
    taplo fmt
