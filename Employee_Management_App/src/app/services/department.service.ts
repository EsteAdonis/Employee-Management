import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface DepartmentWriteRequest {
  departName: string | null;
  isActive: boolean | null;
}

export interface Department extends DepartmentWriteRequest {
  departmentId: number;
}

@Injectable({ providedIn: 'root' })
export class DepartmentService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5226/api/Deparment';

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(this.baseUrl);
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
