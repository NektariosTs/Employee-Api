import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { Employee } from '../shared/interfaces/employees';

const API_URL = `${environment.apiUrl}/employees`;

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  getSkills(): Observable<any> {
    return this.http.get<any>(`${environment.apiUrl}/skills`);
  }
  private http = inject(HttpClient);

  constructor() { }

  getEmployees() : Observable<Employee[]> {
    return this.http.get<Employee[]>(API_URL);
  }

  getEmployeeById(id: string) : Observable<Employee> {
    return this.http.get<Employee>(`${API_URL}/${id}`);
  }

  addEmployee(employee: Employee) : Observable<Employee> {
    return this.http.post<Employee>(API_URL, employee);
  }

  updateEmployee(id: string, employee: Employee) : Observable<void> {
    return this.http.put<void>(`${API_URL}/${id}`, employee);
  }

  deleteEmployee(id: string) : Observable<void> {
    return this.http.delete<void>(`${API_URL}/${id}`);
  }
}
