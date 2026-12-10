# Employee Management Sidebar Design

## Intent

Add a branded, collapsible left sidebar to the employee management pages. Use the login page's dark navy surfaces, blue-gray gradients, and pale blue accent color, following the supplied narrow navigation reference.

## Goals

- Show the title `Employe Management` in the sidebar header.
- Provide clearly named navigation links for Dashboard, New Employee, Employee List, Department, and Designation.
- Use Font Awesome icons and Angular router navigation, with a visible active-page state.
- Let users collapse and expand the sidebar; keep navigation usable on small screens.

## Non-goals

- Add login to the sidebar; login remains its own route outside the shared employee-page layout.
- Change page routes, page behavior, or authentication.
- Add navigation entries for layout-only components.

## Constraints and context

- `app.routes.ts` already places the five employee pages under the shared `Header` route component.
- Login is routed separately at `/login` and supplies the visual style to reuse.
- Font Awesome is not currently listed in the Angular app dependencies.

## Approaches

1. **Dedicated Sidebar component hosted by Header (proposed).** Keeps the navigation and its toggle behavior self-contained while the existing Header owns the shared page layout and router outlet. This fits the distinct left rail in the reference.
2. **Put all sidebar markup and state in Header.** This adds fewer files but mixes navigation controls with the page layout component.

The proposed choice is the dedicated Sidebar component, styled to match login and connected with Angular `routerLink`/active-route directives. Use the Font Awesome free icon package so the icons are bundled with the application.

## Interaction and visual details

- The expanded rail shows the brand title and icon-plus-label links.
- A clearly labeled toggle collapses the rail to an icon rail on wider screens and reopens it.
- On narrow screens, the toggle opens a dismissible navigation drawer; links remain named and keyboard accessible.
- Apply `aria-expanded`, accessible labels, visible keyboard focus, and reduced-motion-aware transitions.
- Preserve the existing page outlet and routes.

## Builder decisions

- Use the existing `Header` component as the application shell for the five pages.
- Keep the exact requested title spelling, `Employe Management`.
- Use concise page labels matching the components' purpose and routes.
