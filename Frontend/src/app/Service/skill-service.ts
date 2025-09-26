import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { Skills } from '../shared/interfaces/skills';
import { Observable } from 'rxjs/internal/Observable';

const APIS_SKILL_URL = `${environment.apiUrl}/skills`;

@Injectable({
  providedIn: 'root',
})
export class SkillService {
  private http = inject(HttpClient);

  constructor() {}

  getSkills(): Observable<Skills[]> {
    return this.http.get<Skills[]>(APIS_SKILL_URL);
  }

  addSkill(skill: Skills): Observable<Skills> {
    return this.http.post<Skills>(APIS_SKILL_URL, skill);
  }

  updateSkill(id: string, skill: Skills): Observable<void> {
    return this.http.put<void>(`${APIS_SKILL_URL}/${id}`, skill);
  }

  deleteSkill(id: string): Observable<void> {
    return this.http.delete<void>(`${APIS_SKILL_URL}/${id}`);
  }
}
