export interface TodoItem {
  id: number;
  title: string;
  description: string | null;
  createdAt: string;
  dueDate: string | null;
  priority: number;
  priorityText: string;
  isCompleted: boolean;
}

export interface CreateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface UpdateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface FilterParams {
  status?: string;
  priority?: string;
  sortField?: string;
  sortDirection?: string;
}