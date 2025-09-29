import { TaskPriority } from './task-priority.enum';

export interface TaskFilter {
  search?: string;
  isCompleted?: boolean | null;
  priority?: TaskPriority | null;
  tags?: string[];
  taskCategoryId?: string | null;
  dueAfter?: string | null;
  dueBefore?: string | null;
}