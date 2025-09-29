import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { Task } from '../models/task.model';
import { PagedResult } from '../models/paged-result.model';
import { TaskFilter } from '../models/task-filter.model';
import { TaskCategory } from '../models/task-category.model';
import { TaskCreateRequest, TaskUpdateRequest } from '../models/task-request.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TaskApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl;

  getTasks(filter: TaskFilter): Observable<PagedResult<Task>> {
    let params = new HttpParams();

    const addParam = (key: string, value: string | null | undefined) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.append(key, value);
      }
    };

    addParam('search', filter.search);
    if (filter.isCompleted !== null && filter.isCompleted !== undefined) {
      params = params.append('isCompleted', String(filter.isCompleted));
    }

    addParam('priority', filter.priority ?? undefined);
    addParam('taskCategoryId', filter.taskCategoryId ?? undefined);
    addParam('dueAfter', filter.dueAfter ?? undefined);
    addParam('dueBefore', filter.dueBefore ?? undefined);

    filter.tags?.forEach((tag) => addParam('tags', tag));

    return this.http.get<PagedResult<Task>>(`${this.baseUrl}/tasks`, { params });
  }

  getTask(id: string): Observable<Task> {
    return this.http.get<Task>(`${this.baseUrl}/tasks/${id}`);
  }

  getCategories(): Observable<TaskCategory[]> {
    return this.http.get<TaskCategory[]>(`${this.baseUrl}/categories`).pipe(
      map((categories) => categories.sort((a, b) => a.order - b.order || a.name.localeCompare(b.name)))
    );
  }

  createTask(payload: TaskCreateRequest): Observable<Task> {
    return this.http.post<Task>(`${this.baseUrl}/tasks`, payload);
  }

  updateTask(id: string, payload: TaskUpdateRequest): Observable<Task> {
    return this.http.put<Task>(`${this.baseUrl}/tasks/${id}`, payload);
  }

  updateCompletion(id: string, isCompleted: boolean): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/tasks/${id}/completion`, { isCompleted });
  }

  deleteTask(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/tasks/${id}`);
  }

  resetDemoData(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/demo/reset`, {});
  }
}