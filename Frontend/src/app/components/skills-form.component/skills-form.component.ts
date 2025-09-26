import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { SkillService } from 'src/app/Service/skill-service';

@Component({
  selector: 'app-skills-form.component',
  imports: [FormsModule,CommonModule,ReactiveFormsModule],
  templateUrl: './skills-form.component.html',
  styleUrl: './skills-form.component.css',
})
export class SkillsFormComponent {
  private fb = inject(FormBuilder);
  private skillService = inject(SkillService);
  private router = inject(Router);

  skillForm: FormGroup = this.fb.group({
    name: ['', Validators.required],
    description: ['', Validators.required],
  });
  

  onSubmit() {
    if (this.skillForm.valid) {
      this.skillService.addSkill(this.skillForm.value).subscribe({
        next: (response) => {
          console.log('Skill added successfully', response);
          this.router.navigate(['/skills']);
          this.skillForm.reset();
        },
        error: (error) => {
          console.error('Error adding skill', error);
        },
      });
    }
  }
}
