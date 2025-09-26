import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs/internal/Observable';
import { EmployeeService } from 'src/app/Service/employee-service';
import { Employee } from 'src/app/shared/interfaces/employees';

@Component({
  selector: 'app-employee-list-component',
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-list-component.html',
  styleUrls: ['./employee-list-component.css'],
})
export class EmployeeListComponent implements OnInit {
  private empService = inject(EmployeeService);
 
  employees: Employee[] = [];

  selectedEmployee: Employee = {
    id: '',
    first_name: '',
    last_name: '',
    email: '',
    position: '',
    department: '',
    salary: 0,
    skills: [],
  };
  
allSkills: any;

  ngOnInit(): void {
    this.empService.getEmployees().subscribe((data) => {
      this.employees = data.map((emp) => ({
        ...emp,
        skills: emp.skills || [], // Ensure skills is an array, default to empty array if undefined
      }));
      console.log(this.employees);
    });
  
    this.empService.getSkills().subscribe((data) => {
      this.allSkills = data;
      console.log('All Skills:', this.allSkills);
    });
  }


    onUpdate(emp: Employee): void {
    this.selectedEmployee = { ...emp };

    const modalEl = document.getElementById('updateEmployeeModal');
    if (modalEl) {
      const modal = new (window as any).bootstrap.Modal(modalEl);
      modal.show();
    }
  }

    onSubmitUpdate(): void {
      const updateRequest = {
        id: this.selectedEmployee.id,
        first_name: this.selectedEmployee.first_name,
        last_name: this.selectedEmployee.last_name,
        email: this.selectedEmployee.email,
        position: this.selectedEmployee.position,
        department: this.selectedEmployee.department,
        salary: this.selectedEmployee.salary,
        skills: this.selectedEmployee.skills.map((skill:any) => typeof skill === 'string' ? skill : skill.id) || []
      };
      


    this.empService.updateEmployee(this.selectedEmployee.id, updateRequest)
      .subscribe({
        next: () => {
          console.log('Employee updated successfully', this.selectedEmployee);
          console.log(this.selectedEmployee.id);
          this.empService.getEmployees().subscribe(data => {
            this.employees = data.map(emp => ({
              ...emp,
              skills: emp.skills || []
            }));
          });

          // Κλείσιμο modal
          const modalEl = document.getElementById('updateEmployeeModal');
          if (modalEl) {
            const modal = (window as any).bootstrap.Modal.getInstance(modalEl);
            if (modal) modal.hide();
          }
        },
        error: err => console.error('Error updating employee:', err)
      });
  }



  onDelete(id: string): void {
    if (confirm('Are you sure you want to delete this employee?')) {
      this.empService.deleteEmployee(id).subscribe({
        next: () => {
          console.log('Employee deleted successfully');
          this.employees = this.employees.filter((emp) => emp.id !== id);
        },
        error: (err) => console.error('Error deleting employee:', err),
      });  
    }
  }


  
}
