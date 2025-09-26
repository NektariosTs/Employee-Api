
import { RouterModule, Routes } from '@angular/router';
import { EmployeeListComponent } from './app/components/employee-list-component/employee-list-component';
import { EmployeeFormComponent } from './app/components/employee-form.component/employee-form.component';
import { EmployeeDetailComponent } from './app/components/employee-detail.component/employee-detail.component';
import { SkillsListComponent } from './app/components/skills-list.component/skills-list.component';
import { SkillsFormComponent } from './app/components/skills-form.component/skills-form.component';
import { Navbar } from './app/components/navbar/navbar';

export const routes: Routes = [
  { path: '', redirectTo: 'employees', pathMatch: 'full'},
  { path: 'employees', component: EmployeeListComponent },
  { path: 'employees/create', component: EmployeeFormComponent },
  {path: 'employees/:id', component:EmployeeDetailComponent},
  {path: 'skills', component: SkillsListComponent},
  {path: 'skills/create', component:SkillsFormComponent},
  
];
 
