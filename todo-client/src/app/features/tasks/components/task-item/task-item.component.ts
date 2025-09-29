import { CommonModule, DatePipe, NgClass, NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Task } from '../../../../core/models/task.model';

@Component({
  selector: 'app-task-item',
  standalone: true,
  imports: [CommonModule, DatePipe, NgClass, NgFor, NgIf],
  templateUrl: './task-item.component.html',
  styleUrl: './task-item.component.scss'
})
export class TaskItemComponent {
  @Input() task!: Task;
  @Input() selected = false;

  @Output() toggleCompletion = new EventEmitter<boolean>();
  @Output() edit = new EventEmitter<void>();
  @Output() remove = new EventEmitter<void>();
  @Output() selectTask = new EventEmitter<void>();

  onToggle(event: Event) {
    const checked = (event.target as HTMLInputElement).checked;
    this.toggleCompletion.emit(checked);
  }
}