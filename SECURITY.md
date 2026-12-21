# Security Policy

## Reporting a vulnerability

**Please do not open a public issue for a security vulnerability.** Obelisk is a template: its code is
copied into downstream projects, so a public report describes a weakness in every application derived
from it, not just in this repository.

Report privately through GitHub instead:

1. Go to the [Security tab](https://github.com/onebeyond/onebeyond-studio-obelisk/security) of this repository.
2. Select **Report a vulnerability**.
3. Fill in the form. This creates a draft security advisory that only the maintainers can see.

> [!NOTE]
> This requires *Private vulnerability reporting* to be enabled on the repository
> (`Settings` → `Advanced Security` → `Private vulnerability reporting`). If the button is not
> present, contact the maintainers directly — see **Alternative contact** below.

<!-- TODO(maintainers): add a monitored security contact address here, e.g. security@<domain>.
     Without it, reporters have no fallback when private reporting is unavailable. -->

**Alternative contact:** _to be completed by the maintainers._

### What to include

The more of this you can provide, the faster a fix lands:

- The affected file and line, or the affected endpoint.
- The version or commit you tested against.
- What an attacker can achieve, and the preconditions they need.
- Steps to reproduce, or a minimal proof of concept.
- Any suggested remediation.

### What happens next

1. A maintainer acknowledges the report and opens a draft advisory to coordinate.
2. The fix is developed, where appropriate in a temporary private fork attached to the advisory.
3. The advisory is published once a fix is available.

Because Obelisk is not distributed as a package, publishing an advisory does **not** generate automatic
Dependabot alerts for projects built from the template. Where a finding affects code already copied
downstream — for example a credential that shipped in the repository — maintainers should notify known
consumers directly in addition to publishing.

## Supported versions

Obelisk is a template rather than a released library, and there are no maintained release branches.
Security fixes are applied to `main` only. Projects generated from the template are responsible for
tracking fixes and applying them to their own copy.

## Scope

In scope:

- The application code under `src/`.
- Infrastructure definitions under `devops/`, including Terraform and the CI/CD pipelines.
- Default configuration shipped in the repository that would be insecure if used as-is.

Out of scope:

- Vulnerabilities in third-party dependencies with no Obelisk-specific exploit path. Report these
  upstream; Dependabot and the NuGet audit cover them here.
- Findings that depend on a deployment having removed a control the template provides by default.
