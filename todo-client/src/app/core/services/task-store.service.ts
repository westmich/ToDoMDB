import { Injectable } from '@angular/core';
import { BehaviorSubject, EMPTY, finalize, forkJoin, catchError } from 'rxjs';
import { Task } from '../models/task.model';
import { TaskCategory } from '../models/task-category.model';
import { TaskFilter } from '../models/task-filter.model';
import { TaskApiService } from './task-api.service';
import { NotificationService } from './notification.service';
import { TaskCreateRequest, TaskUpdateRequest } from '../models/task-request.model';
import { TaskPriority } from '../models/task-priority.enum';

const DEFAULT_FILTER: TaskFilter = {
  isCompleted: null,
  priority: null,
  taskCategoryId: null,
  tags: []
};

@Injectable({ providedIn: 'root' })
export class TaskStoreService {
  private readonly tasksSubject = new BehaviorSubject<Task[]>([]);
  readonly tasks$ = this.tasksSubject.asObservable();

  private readonly categoriesSubject = new BehaviorSubject<TaskCategory[]>([]);
  readonly categories$ = this.categoriesSubject.asObservable();

  private readonly loadingSubject = new BehaviorSubject<boolean>(false);
  readonly loading$ = this.loadingSubject.asObservable();

  private readonly filterSubject = new BehaviorSubject<TaskFilter>({ ...DEFAULT_FILTER });
  readonly filters$ = this.filterSubject.asObservable();

  private readonly selectedTaskIdSubject = new BehaviorSubject<string | null>(null);
  readonly selectedTaskId$ = this.selectedTaskIdSubject.asObservable();

  private totalCount = 0;

  getTotalCount(): number {
    return this.totalCount;
  }

  constructor(
    private readonly api: TaskApiService,
    private readonly notifications: NotificationService
  ) {}

  initialize() {
    this.loadingSubject.next(true);

    forkJoin({
      categories: this.api.getCategories(),
      tasks: this.api.getTasks(this.filterSubject.value)
    })
      .pipe(finalize(() => this.loadingSubject.next(false)))
      .subscribe({
        next: ({ categories, tasks }) => {
          this.categoriesSubject.next(categories);
          this.tasksSubject.next(tasks.items);
          this.totalCount = tasks.totalCount;
          this.syncSelectedTask(tasks.items);
        },
        error: () => this.notifications.error('Failed to load initial data.')
      });
  }

  refreshTasks() {
    this.loadingSubject.next(true);
    this.api
      .getTasks(this.filterSubject.value)
      .pipe(finalize(() => this.loadingSubject.next(false)))
      .subscribe({
        next: (paged) => {
          this.tasksSubject.next(paged.items);
          this.totalCount = paged.totalCount;
          this.syncSelectedTask(paged.items);
        },
        error: () => this.notifications.error('Failed to refresh tasks.')
      });
  }

  applyFilters(filters: TaskFilter) {
    this.filterSubject.next({ ...DEFAULT_FILTER, ...filters });
    this.selectTask(null);
    this.refreshTasks();
  }

  clearFilters() {
    this.filterSubject.next({ ...DEFAULT_FILTER });
    this.selectTask(null);
    this.refreshTasks();
  }

  selectTask(id: string | null) {
    this.selectedTaskIdSubject.next(id);
  }

  createTask(payload: TaskCreateRequest) {
    this.loadingSubject.next(true);
    this.api
      .createTask(payload)
      .pipe(finalize(() => this.loadingSubject.next(false)))
      .subscribe({
        next: (task) => {
          this.notifications.success('Task created.');
          this.selectTask(task.id);
          this.refreshTasks();
        },
        error: () => this.notifications.error('Failed to create task.')
      });
  }

  updateTask(id: string, payload: TaskUpdateRequest) {
    this.loadingSubject.next(true);
    this.api
      .updateTask(id, payload)
      .pipe(finalize(() => this.loadingSubject.next(false)))
      .subscribe({
        next: (task) => {
          this.notifications.success('Task updated.');
          this.selectTask(task.id);
          this.refreshTasks();
        },
        error: () => this.notifications.error('Failed to update task.')
      });
  }

  toggleCompletion(id: string, isCompleted: boolean) {
    this.api
      .updateCompletion(id, isCompleted)
      .pipe(catchError(() => {
        this.notifications.error('Unable to update task status.');
        return EMPTY;
      }))
      .subscribe(() => {
        this.notifications.success('Task status updated.');
        this.refreshTasks();
      });
  }

  deleteTask(id: string) {
    if (this.selectedTaskIdSubject.value === id) {
      this.selectTask(null);
    }

    this.api
      .deleteTask(id)
      .pipe(catchError(() => {
        this.notifications.error('Failed to delete task.');
        return EMPTY;
      }))
      .subscribe(() => {
        this.notifications.success('Task deleted.');
        this.refreshTasks();
      });
  }

  resetDemo() {
    this.loadingSubject.next(true);
    this.selectTask(null);
    this.api
      .resetDemoData()
      .pipe(finalize(() => this.loadingSubject.next(false)))
      .subscribe({
        next: () => {
          this.notifications.success('Demo data has been reset.');
          this.refreshTasks();
          this.loadCategories();
        },
        error: () => this.notifications.error('Failed to reset demo data.')
      });
  }

  private loadCategories() {
    this.api
      .getCategories()
      .pipe(catchError(() => {
        this.notifications.error('Failed to load categories.');
        return EMPTY;
      }))
      .subscribe((categories) => this.categoriesSubject.next(categories));
  }

  private syncSelectedTask(items: Task[]) {
    const selectedId = this.selectedTaskIdSubject.value;
    if (!selectedId) {
      return;
    }

    const match = items.find((task) => task.id === selectedId);
    if (!match) {
      this.selectTask(null);
    }
  }

  static defaultCreatePayload(): TaskCreateRequest {
    return {
      title: '',
      description: '',
      dueDate: null,
      priority: TaskPriority.Medium,
      tags: [],
      taskCategoryId: null
    };
  }
}