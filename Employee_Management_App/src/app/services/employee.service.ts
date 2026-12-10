import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface EmployeeWriteRequest {
  employeeName: string | null;
  contactNumber: string;
  email: string;
  city: string;
  state: string;
  zipCode: string | null;
  alterContactNumber: string | null;
  address: string | null;
  designationId: number;
  createdDate: string | null;
  modifiedDate: number | null;
}

export interface Employee extends EmployeeWriteRequest {
  employeeId: number;
}

export interface EmployeePage {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  items: Employee[];
}

export interface EmployeeLoginRequest {
  email: string;
  contactNumber: string;
}

export interface EmployeeLoginResponse {
  employeeId: number;
  employeeName: string | null;
  email: string;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5226/api/Employee';

  login(request: EmployeeLoginRequest): Observable<EmployeeLoginResponse> {
    return this.http.post<EmployeeLoginResponse>(`${this.baseUrl}/login`, request);
  }

  getEmployees(page: number, pageSize: number): Observable<EmployeePage> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<EmployeePage>(this.baseUrl, { params });
  }

  getEmployee(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.baseUrl}/${id}`);
  }

  createEmployee(employee: EmployeeWriteRequest): Observable<Employee> {
    return this.http.post<Employee>(this.baseUrl, employee);
  }

  updateEmployee(id: number, employee: EmployeeWriteRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, {
      ...employee,
      employeeId: id,
    });
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
