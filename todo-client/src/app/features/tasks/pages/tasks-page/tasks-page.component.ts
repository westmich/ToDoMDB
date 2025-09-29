import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TaskStoreService } from '../../../../core/services/task-store.service';
import { TaskListComponent } from '../../components/task-list/task-list.component';
import { TaskFiltersComponent } from '../../components/task-filters/task-filters.component';
import { TaskFormComponent } from '../../components/task-form/task-form.component';
import { TaskToolbarComponent } from '../../components/task-toolbar/task-toolbar.component';
import { TaskDetailComponent } from '../../components/task-detail/task-detail.component';
import { Task } from '../../../../core/models/task.model';
import { TaskFilter } from '../../../../core/models/task-filter.model';
import { TaskCreateRequest, TaskUpdateRequest } from '../../../../core/models/task-request.model';

@Component({
  selector: 'app-tasks-page',
  standalone: true,
  imports: [
    CommonModule,
    TaskListComponent,
    TaskFiltersComponent,
    TaskFormComponent,
    TaskToolbarComponent,
    TaskDetailComponent
  ],
  templateUrl: './tasks-page.component.html',
  styleUrl: './tasks-page.component.scss'
})
export class TasksPageComponent implements OnInit {
  private readonly store = inject(TaskStoreService);

  readonly tasks$ = this.store.tasks$;
  readonly filters$ = this.store.filters$;
  readonly categories$ = this.store.categories$;
  readonly loading$ = this.store.loading$;
  readonly selectedTaskId$ = this.store.selectedTaskId$;

  private readonly editMode = signal<'create' | 'edit'>('create');
  readonly mode = computed(() => this.editMode());
  private readonly tasksSignal = toSignal(this.tasks$, { initialValue: [] as Task[] });
  private readonly selectedTaskIdSignal = toSignal(this.selectedTaskId$, { initialValue: null });
  private readonly currentTaskSignal = computed(() => {
    const selectedId = this.selectedTaskIdSignal();
    if (!selectedId) {
      return null;
    }
    return this.tasksSignal().find((task) => task.id === selectedId) ?? null;
  });

  ngOnInit(): void {
    this.store.initialize();
  }

  handleApplyFilters(filter: TaskFilter) {
    this.store.applyFilters(filter);
    this.editMode.set('create');
  }

  handleResetFilters() {
    this.store.clearFilters();
    this.editMode.set('create');
  }

  handleToggleCompletion(payload: { id: string; isCompleted: boolean }) {
    this.store.toggleCompletion(payload.id, payload.isCompleted);
  }

  openCreateForm() {
    this.editMode.set('create');
    this.store.selectTask(null);
  }

  openEditForm(task: Task) {
    this.editMode.set('edit');
    this.store.selectTask(task.id);
  }

  onCreate(payload: TaskCreateRequest) {
    this.store.createTask(payload);
    this.editMode.set('create');
  }

  onUpdate(payload: TaskUpdateRequest) {
    const current = this.taskForForm;
    if (!current) {
      return;
    }
    this.store.updateTask(current.id, payload);
  }

  onDelete(task: Task) {
    this.store.deleteTask(task.id);
    this.editMode.set('create');
  }

  onSelectTask(task: Task) {
    this.openEditForm(task);
  }

  handleResetDemo() {
    this.store.resetDemo();
    this.editMode.set('create');
  }

  cancelEdit() {
    this.openCreateForm();
  }

  get totalCount() {
    return this.store.getTotalCount();
  }

  get taskForForm() {
    return this.currentTaskSignal();
  }
}