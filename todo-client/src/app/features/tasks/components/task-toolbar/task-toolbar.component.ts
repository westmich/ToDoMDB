import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-task-toolbar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './task-toolbar.component.html',
  styleUrl: './task-toolbar.component.scss'
})
export class TaskToolbarComponent {
  @Input() loading = false;
  @Output() resetDemo = new EventEmitter<void>();
  @Output() addTask = new EventEmitter<void>();
}