import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Task } from '../../../../core/models/task.model';
import { TaskItemComponent } from '../task-item/task-item.component';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule, TaskItemComponent],
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.scss'
})
export class TaskListComponent {
  @Input() tasks: Task[] | null = [];
  @Input() selectedTaskId: string | null = null;
  @Input() loading = false;
  @Input() totalCount = 0;

  @Output() editTask = new EventEmitter<Task>();
  @Output() deleteTask = new EventEmitter<Task>();
  @Output() toggleCompletion = new EventEmitter<{ id: string; isCompleted: boolean }>();
  @Output() selectTask = new EventEmitter<Task>();

  trackById = (_: number, task: Task) => task.id;
}