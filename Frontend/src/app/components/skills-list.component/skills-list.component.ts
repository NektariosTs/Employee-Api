import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { SkillService } from 'src/app/Service/skill-service';
import { Skills } from 'src/app/shared/interfaces/skills';

@Component({
  selector: 'app-skills-list.component',
  imports: [CommonModule],
  templateUrl: './skills-list.component.html',
  styleUrl: './skills-list.component.css',
})
export class SkillsListComponent implements OnInit {
  private skillsService = inject(SkillService);
  skillsList: Skills[] = [];

  selectedSkill: Skills = {
    id: '',
    name: '',
    description: '',
  };

  ngOnInit(): void {
    this.skillsService.getSkills().subscribe((data) => {
      this.skillsList = data.map((skill) => ({
        ...skill,
        // Ensure employees is an array, default to empty array if undefined
      }));
      console.log(this.skillsList);
    });
  }

  onUpdate(skill: Skills): void {
    this.selectedSkill = { ...skill };

    const modalEl = document.getElementById('updateSkillModal');
    if (modalEl) {
      const modal = new (window as any).bootstrap.Modal(modalEl);
      modal.show();
    }
  }

  onSubmitUpdate(): void {
    this.skillsService
      .updateSkill(this.selectedSkill.id, this.selectedSkill)
      .subscribe({
        next: () => {
          // Refresh the skills list after update
          this.skillsService.getSkills().subscribe((data) => {
            this.skillsList = data.map((skill) => ({
              ...skill,
              // Ensure employees is an array, default to empty array if undefined
            }));
          });

          // Close modal
          const modalEl = document.getElementById('updateSkillModal');
          if (modalEl) {
            const modal = (window as any).bootstrap.Modal.getInstance(modalEl);
            if (modal) modal.hide();
          }
        },
        error: (err) => console.error('Error updating skill:', err),
      });
  }

  onDelete(id: string): void {
    if (confirm('Are you sure you want to delete this skill?')) {
      this.skillsService.deleteSkill(id).subscribe({
        next: () => {
          console.log('Skill deleted successfully');
          this.skillsList = this.skillsList.filter((skill) => skill.id !== id);
        },
        error: (err) => console.error('Error deleting skill:', err),
      });
    }
  }
}
