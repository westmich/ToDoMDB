import { TaskCategory } from './task-category.model';
import { TaskPriority } from './task-priority.enum';

export interface Task {
  id: string;
  title: string;
  description?: string | null;
  dueDate?: string | null;
  priority: TaskPriority;
  tags: string[];
  isCompleted: boolean;
  createdAt: string;
  updatedAt: string;
  taskCategoryId?: string | null;
  category?: TaskCategory | null;
}