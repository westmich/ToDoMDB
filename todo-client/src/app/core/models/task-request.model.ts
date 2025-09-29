import { TaskPriority } from './task-priority.enum';

export interface TaskCreateRequest {
  title: string;
  description?: string | null;
  dueDate?: string | null;
  priority: TaskPriority;
  tags: string[];
  taskCategoryId?: string | null;
}

export interface TaskUpdateRequest extends TaskCreateRequest {
  isCompleted: boolean;
}