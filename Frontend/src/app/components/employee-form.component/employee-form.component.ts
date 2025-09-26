import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { EmployeeService } from 'src/app/Service/employee-service';
import { SkillService } from 'src/app/Service/skill-service';
import { Employee } from 'src/app/shared/interfaces/employees';
import { Skills } from 'src/app/shared/interfaces/skills';

@Component({
  selector: 'app-employee-form.component',
  imports: [CommonModule, ReactiveFormsModule,FormsModule],
  templateUrl: './employee-form.component.html',
  styleUrl: './employee-form.component.css',
})
export class EmployeeFormComponent {
  private fb = inject(FormBuilder);
  private empService = inject(EmployeeService);
  private router = inject(Router);
  private skillsService = inject(SkillService);

  employeeForm: FormGroup = this.fb.group({
    first_name: ['', Validators.required],
    last_name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    position: ['', Validators.required],
    department: ['', Validators.required],
    salary: [0, Validators.required],
    skills: [[]],
  });

  allSkills: Skills[] = [];

  ngOnInit() {
    //bring all skills from the service
    this.skillsService.getSkills().subscribe({
      next: (data) => (this.allSkills = data),
      error: (err) => console.error(err),
    });
  }

  onSubmit() {
    if (this.employeeForm.valid) {
      const newEmployee = {
        ...this.employeeForm.value,
        skills: this.employeeForm.value.skills.map((s: any) =>
          typeof s === 'string' ? s : s.id,
        ), // Ensure we send only IDs
      };

      this.empService.addEmployee(newEmployee).subscribe({
        next: (res) => {
          console.log('Employee added successfully', res);
          this.router.navigate(['/employees']);
        },
        error: (err) => {
          console.error('Error adding employee', err);
        },
      });
    }
  }
}

// onSubmit() {
//   if (this.employeeForm.valid) {
//     const newEmployee: Employee = this.employeeForm.value;
//     this.empService.addEmployee(newEmployee).subscribe({
//       next: (res) => {
//         console.log('Employee added successfully', res);
//         this.router.navigate(['/employees']);
//       },
//       error: (err) => {
//         console.error('Error adding employee', err);
//       },
//     });
//   }
// }
// onSubmit() {
//   if (this.employeeForm.valid) {
//     const formValue = this.employeeForm.value;

//     // Αν το backend θέλει μόνο τα IDs των skills
//     const newEmployee: Employee = {
//       ...formValue,
//       skills: formValue.skills.map((s: Skills) => s.id), // μετατρέπουμε σε array από ids
//     };

//     this.empService.addEmployee(newEmployee).subscribe({
//       next: (res) => {
//         console.log('Employee added successfully', res);
//         this.router.navigate(['/employees']);
//       },
//       error: (err) => {
//         console.error('Error adding employee', err);
//       },
//     });
//   }
// }
