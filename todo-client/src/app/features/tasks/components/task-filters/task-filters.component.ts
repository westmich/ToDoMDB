import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TaskCategory } from '../../../../core/models/task-category.model';
import { TaskFilter } from '../../../../core/models/task-filter.model';
import { TaskPriority } from '../../../../core/models/task-priority.enum';

type StatusOption = 'all' | 'completed' | 'active';

@Component({
  selector: 'app-task-filters',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-filters.component.html',
  styleUrl: './task-filters.component.scss'
})
export class TaskFiltersComponent implements OnChanges {
  @Input() categories: TaskCategory[] | null = [];
  @Input() filters: TaskFilter | null = null;

  @Output() apply = new EventEmitter<TaskFilter>();
  @Output() reset = new EventEmitter<void>();

  readonly priorities = Object.values(TaskPriority);

  form: FormGroup;

  constructor(private readonly fb: FormBuilder) {
    this.form = this.fb.group({
      search: [''],
      status: ['all' as StatusOption],
      priority: [''],
      taskCategoryId: [''],
      tags: [''],
      dueAfter: [''],
      dueBefore: ['']
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['filters'] && this.filters) {
      this.patchForm(this.filters);
    }
  }

  submit() {
    const raw = this.form.getRawValue();
    const filter: TaskFilter = {
      search: raw.search?.trim() || undefined,
      isCompleted: this.parseStatus(raw.status),
      priority: raw.priority || null,
      taskCategoryId: raw.taskCategoryId || null,
      dueAfter: raw.dueAfter || null,
      dueBefore: raw.dueBefore || null,
      tags: this.parseTags(raw.tags)
    };

    this.apply.emit(filter);
  }

  clear() {
    this.form.reset({
      search: '',
      status: 'all' as StatusOption,
      priority: '',
      taskCategoryId: '',
      tags: '',
      dueAfter: '',
      dueBefore: ''
    });
    this.reset.emit();
  }

  private patchForm(filter: TaskFilter) {
    this.form.patchValue({
      search: filter.search ?? '',
      status: this.formatStatus(filter.isCompleted),
      priority: filter.priority ?? '',
      taskCategoryId: filter.taskCategoryId ?? '',
      tags: filter.tags?.join(', ') ?? '',
      dueAfter: filter.dueAfter ?? '',
      dueBefore: filter.dueBefore ?? ''
    }, { emitEvent: false });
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

  private parseStatus(status: StatusOption): boolean | null {
    switch (status) {
      case 'completed':
        return true;
      case 'active':
        return false;
      default:
        return null;
    }
  }

  private formatStatus(isCompleted: boolean | null | undefined): StatusOption {
    if (isCompleted === true) {
      return 'completed';
    }
    if (isCompleted === false) {
      return 'active';
    }
    return 'all';
  }
}