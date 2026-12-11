import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, ElementRef, OnInit, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, finalize } from 'rxjs';
import { Department, DepartmentService } from '../../services/department.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-deparment',
  styleUrl: './deparment.css',
  templateUrl: './deparment.html',
})
export class Deparment implements OnInit {
  private readonly service = inject(DepartmentService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  private readonly formHeading = viewChild<ElementRef<HTMLHeadingElement>>('formHeading');

  protected readonly departments = signal<Department[]>([]);
  protected readonly page = signal(1);
  protected readonly pageSize = 5;
  protected readonly totalCount = signal(0);
  protected readonly totalPages = signal(0);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly editingId = signal<number | null>(null);
  protected readonly fetchingId = signal<number | null>(null);
  protected readonly deletingId = signal<number | null>(null);
  protected readonly pendingDeleteId = signal<number | null>(null);
  protected readonly loadError = signal('');
  protected readonly actionError = signal('');
  protected readonly successMessage = signal('');
  protected readonly form = this.formBuilder.nonNullable.group({
    departName: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(50)]],
    isActive: [true, Validators.required],
  });

  ngOnInit(): void {
    this.loadDepartments();
  }

  protected busy(): boolean {
    return this.loading() || this.saving() || this.fetchingId() !== null || this.deletingId() !== null;
  }

  protected loadDepartments(): void {
    if (this.loading()) return;
    this.loading.set(true);
    this.loadError.set('');
    this.service.getDepartments(this.page(), this.pageSize)
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loading.set(false)))
      .subscribe({
        next: result => {
          this.departments.set(result.items);
          this.totalCount.set(result.totalCount);
          this.totalPages.set(result.totalPages);
        },
        error: error => this.loadError.set(this.errorMessage(error, 'Unable to load departments. Please retry.')),
      });
  }

  protected changePage(page: number): void {
    if (this.busy() || page < 1 || page > this.totalPages() || page === this.page()) return;
    this.page.set(page);
    this.pendingDeleteId.set(null);
    this.loadDepartments();
  }

  protected editDepartment(id: number): void {
    if (this.busy()) return;
    this.clearMessages();
    this.pendingDeleteId.set(null);
    this.fetchingId.set(id);
    this.service.getDepartment(id)
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.fetchingId.set(null)))
      .subscribe({
        next: department => {
          this.editingId.set(department.departmentId);
          this.form.reset({ departName: department.departName ?? '', isActive: department.isActive ?? false });
          this.formHeading()?.nativeElement.focus();
        },
        error: error => this.actionError.set(this.errorMessage(error, 'Unable to open this department. Please try again.')),
      });
  }

  protected cancelEdit(): void {
    if (this.busy()) return;
    this.resetForm();
    this.clearMessages();
  }

  protected onSubmit(): void {
    if (this.busy()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.clearMessages();
    this.pendingDeleteId.set(null);
    this.saving.set(true);
    const id = this.editingId();
    const value = this.form.getRawValue();
    const request = { departName: value.departName.trim(), isActive: value.isActive };
    const operation: Observable<Department | void> = id === null
      ? this.service.createDepartment(request)
      : this.service.updateDepartment(id, request);
    operation.pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => {
          this.resetForm();
          this.successMessage.set(id === null ? 'Department created successfully.' : 'Department updated successfully.');
          this.loadDepartments();
        },
        error: error => this.actionError.set(this.errorMessage(error, 'Unable to save the department. Please try again.')),
      });
  }

  protected requestDelete(id: number): void {
    if (this.busy()) return;
    this.clearMessages();
    this.pendingDeleteId.set(id);
  }

  protected deleteDepartment(id: number): void {
    if (this.busy() || this.pendingDeleteId() !== id) return;
    this.clearMessages();
    this.deletingId.set(id);
    this.service.deleteDepartment(id)
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.deletingId.set(null)))
      .subscribe({
        next: () => {
          this.pendingDeleteId.set(null);
          if (this.editingId() === id) this.resetForm();
          this.successMessage.set('Department deleted successfully.');
          this.loadDepartments();
        },
        error: error => this.actionError.set(this.errorMessage(error, 'Unable to delete the department. Please try again.')),
      });
  }

  private resetForm(): void {
    this.editingId.set(null);
    this.form.reset({ departName: '', isActive: true });
  }

  private clearMessages(): void {
    this.actionError.set('');
    this.successMessage.set('');
  }

  private errorMessage(error: unknown, fallback: string): string {
    if (!(error instanceof HttpErrorResponse)) return fallback;
    if (error.status === 0) return 'Cannot reach the Web API. Check that it is running and try again.';
    if (error.status === 404) return 'This department no longer exists. Refresh the list and try again.';
    if (error.status === 400 || error.status === 409) {
      if (typeof error.error === 'string') return error.error;
      return error.error?.detail || fallback;
    }
    return fallback;
  }
}
