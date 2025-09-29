import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TaskCategory } from '../../../../core/models/task-category.model';
import { Task } from '../../../../core/models/task.model';
import { TaskPriority } from '../../../../core/models/task-priority.enum';
import { TaskCreateRequest, TaskUpdateRequest } from '../../../../core/models/task-request.model';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.scss'
})
export class TaskFormComponent implements OnChanges {
  @Input() categories: TaskCategory[] | null = [];
  @Input() task: Task | null = null;
  @Input() mode: 'create' | 'edit' = 'create';

  @Output() create = new EventEmitter<TaskCreateRequest>();
  @Output() update = new EventEmitter<TaskUpdateRequest>();
  @Output() cancelEdit = new EventEmitter<void>();

  readonly priorities = Object.values(TaskPriority);

  form: FormGroup;

  constructor(private readonly fb: FormBuilder) {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.maxLength(2000)],
      dueDate: [''],
      priority: [TaskPriority.Medium, Validators.required],
      taskCategoryId: [''],
      tags: [''],
      isCompleted: [false]
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['task']) {
      this.patchForm(this.task);
    }
    if (changes['mode'] && this.mode === 'create') {
      this.form.patchValue({ isCompleted: false });
    }
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const payload = {
      title: value.title.trim(),
      description: value.description?.trim() || null,
      dueDate: value.dueDate || null,
      priority: value.priority,
      taskCategoryId: value.taskCategoryId || null,
      tags: this.parseTags(value.tags)
    } satisfies TaskCreateRequest;

    if (this.mode === 'create') {
      this.create.emit(payload);
      this.form.reset({
        title: '',
        description: '',
        dueDate: '',
        priority: TaskPriority.Medium,
        taskCategoryId: '',
        tags: '',
        isCompleted: false
      });
    } else if (this.mode === 'edit' && this.task) {
      const updatePayload: TaskUpdateRequest = {
        ...payload,
        isCompleted: value.isCompleted
      };
      this.update.emit(updatePayload);
    }
  }

  triggerCancel() {
    this.cancelEdit.emit();
  }

  private patchForm(task: Task | null) {
    if (!task) {
      this.form.reset({
        title: '',
        description: '',
        dueDate: '',
        priority: TaskPriority.Medium,
        taskCategoryId: '',
        tags: '',
        isCompleted: false
      });
      return;
    }

    this.form.reset({
      title: task.title,
      description: task.description ?? '',
      dueDate: task.dueDate ? task.dueDate.substring(0, 10) : '',
      priority: task.priority,
      taskCategoryId: task.taskCategoryId ?? '',
      tags: task.tags.join(', '),
      isCompleted: task.isCompleted
    });
  }

  private parseTags(value: string | null | undefined): string[] {
    if (!value) {
      return [];
    }

    return value
      .split(',')
      .map((tag) => tag.trim())
      .filter((tag) => tag.length > 0);
  }
}