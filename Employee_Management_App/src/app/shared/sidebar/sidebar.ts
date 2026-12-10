import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-sidebar',
  styleUrl: './sidebar.css',
  templateUrl: './sidebar.html',
})
export class Sidebar {
  @Input() collapsed = false;
  @Input() mobileOpen = false;

  @Output() readonly closeRequested = new EventEmitter<void>();
  @Output() readonly toggleRequested = new EventEmitter<void>();

  @ViewChild('sidebarPanel') private sidebarPanel?: ElementRef<HTMLElement>;

  protected readonly links = [
    { icon: 'fa-gauge-high', label: 'Dashboard', route: '/dashboard' },
    { icon: 'fa-user-plus', label: 'New Employee', route: '/new-employee' },
    { icon: 'fa-users', label: 'Employee List', route: '/employee-list' },
    { icon: 'fa-sitemap', label: 'Department', route: '/department' },
    { icon: 'fa-briefcase', label: 'Designation', route: '/designation' },
  ];

  focusInitialElement(): void {
    this.sidebarPanel?.nativeElement.querySelector<HTMLElement>('.navigation-link')?.focus();
  }

  protected trapFocus(event: KeyboardEvent): void {
    if (!this.mobileOpen || event.key !== 'Tab') {
      return;
    }

    const focusableElements = Array.from(
      this.sidebarPanel?.nativeElement.querySelectorAll<HTMLElement>('a[href], button:not([disabled])') ?? [],
    ).filter((element) => element.getClientRects().length > 0);
    const firstElement = focusableElements[0];
    const lastElement = focusableElements[focusableElements.length - 1];

    if (!firstElement || !lastElement) {
      event.preventDefault();
      return;
    }

    if (event.shiftKey && document.activeElement === firstElement) {
      event.preventDefault();
      lastElement.focus();
    } else if (!event.shiftKey && document.activeElement === lastElement) {
      event.preventDefault();
      firstElement.focus();
    }
  }
}
