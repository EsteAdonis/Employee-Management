import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface DepartmentWriteRequest {
  departName: string | null;
  isActive: boolean | null;
}

export interface Department extends DepartmentWriteRequest {
  departmentId: number;
}

export interface DepartmentPage {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  items: Department[];
}

@Injectable({ providedIn: 'root' })
export class DepartmentService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5226/api/Deparment';

  getDepartments(page: number, pageSize: number): Observable<DepartmentPage> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<DepartmentPage>(this.baseUrl, { params });
  }

  getDepartment(id: number): Observable<Department> {
    return this.http.get<Department>(`${this.baseUrl}/${id}`);
  }

  createDepartment(department: DepartmentWriteRequest): Observable<Department> {
    return this.http.post<Department>(this.baseUrl, department);
  }

  updateDepartment(id: number, department: DepartmentWriteRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, {
      ...department,
      departmentId: id,
    });
  }

  deleteDepartment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
