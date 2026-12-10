# Employee Management Sidebar Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a responsive, toggleable Font Awesome sidebar for the five employee pages, styled to match login and titled `Employe Management`.

**Architecture:** Create a focused standalone Sidebar component and host it in the existing `Header` route layout. The sidebar owns its navigation links and toggle behavior; the layout keeps the page outlet beside it. Login remains outside that layout.

**Tech Stack:** Angular standalone components and router directives, Font Awesome Free CSS, existing Bootstrap and CSS.

**Spec:** `docs/superpowers/specs/2026-12-09-employee-management-sidebar-design.md`

## Global Constraints

- Preserve the exact title `Employe Management`.
- Preserve the existing five child routes and keep `/login` outside the sidebar layout.
- Match the login page's dark navy and pale blue visual style.
- Use Font Awesome icons and Angular router navigation.
- Do not add or run tests unless requested.

## Review Focus

- Direct navigation and active-route indication for each of the five existing routes.
- Toggle accessibility, including a stateful accessible label and `aria-expanded`.
- Collapsed links remain identifiable to assistive technology.
- On narrow screens, the drawer opens, dismisses, and leaves page links usable.
- Font Awesome styles load from the installed dependency and do not disrupt existing login styling.

---

### Task 1: Build and integrate the sidebar

**Files:**
- Create: `src/app/shared/sidebar/sidebar.ts`
- Create: `src/app/shared/sidebar/sidebar.html`
- Create: `src/app/shared/sidebar/sidebar.css`
- Modify: `src/app/pages/header/header.ts`
- Modify: `src/app/pages/header/header.html`
- Modify: `src/app/pages/header/header.css`
- Modify: `src/app/app.html`
- Modify: `src/app/app.css`
- Modify: `src/app/app.spec.ts`
- Modify: `src/styles.css`
- Modify: `package.json`
- Modify: `pnpm-lock.yaml`

**Interfaces:**
- Sidebar imports `RouterLink` and `RouterLinkActive` and links to `/dashboard`, `/new-employee`, `/employee-list`, `/department`, and `/designation`.
- Header hosts Sidebar beside its `RouterOutlet`.

- [ ] Add `@fortawesome/fontawesome-free` to the Angular app and load its stylesheet through the global styles entry.
- [ ] Create the standalone Sidebar with the exact title, five named icon links, active-route styling, accessible toggle controls, visible keyboard focus, reduced-motion-aware transitions, and responsive collapsed/drawer states.
- [ ] Replace the Header placeholder with a workspace shell that hosts Sidebar beside the child route outlet; add login-matched shell styling.
- [ ] Remove the root starter heading so it does not appear above routed pages; keep the root router outlet and update the existing starter-heading assertion to reflect that shell.
- [ ] Review the changed files and confirm the links match the route configuration and the login page color palette.
