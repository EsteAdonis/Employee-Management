import { Component, ElementRef, HostListener, ViewChild } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Sidebar } from '../../shared/sidebar/sidebar';

@Component({
  imports: [RouterOutlet, Sidebar],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
})
export class Header {
  protected sidebarCollapsed = false;
  protected mobileMenuOpen = false;
  protected isMobileViewport = this.matchesMobileViewport();

  @ViewChild(Sidebar) private sidebar?: Sidebar;
  @ViewChild('mobileMenuToggle') private mobileMenuToggle?: ElementRef<HTMLButtonElement>;

  protected toggleSidebar(): void {
    this.isMobileViewport = this.matchesMobileViewport();

    if (this.isMobileViewport) {
      this.mobileMenuOpen = !this.mobileMenuOpen;
      if (this.mobileMenuOpen) {
        requestAnimationFrame(() => this.sidebar?.focusInitialElement());
      } else {
        this.restoreFocusToMenuToggle();
      }
      return;
    }

    this.sidebarCollapsed = !this.sidebarCollapsed;
  }

  protected closeMobileNavigation(): void {
    const wasOpen = this.mobileMenuOpen;
    this.mobileMenuOpen = false;
    if (wasOpen) {
      this.restoreFocusToMenuToggle();
    }
  }

  @HostListener('document:keydown.escape')
  protected closeMobileNavigationOnEscape(): void {
    if (this.mobileMenuOpen) {
      this.closeMobileNavigation();
    }
  }

  @HostListener('window:resize')
  protected syncViewportState(): void {
    this.isMobileViewport = this.matchesMobileViewport();
    if (this.isMobileViewport) {
      this.sidebarCollapsed = false;
    } else {
      this.mobileMenuOpen = false;
    }
  }

  private matchesMobileViewport(): boolean {
    return typeof window !== 'undefined' &&
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(max-width: 767.98px)').matches;
  }

  private restoreFocusToMenuToggle(): void {
    requestAnimationFrame(() => this.mobileMenuToggle?.nativeElement.focus());
  }
}
