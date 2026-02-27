import { TodoItem, CreateTodoDto, UpdateTodoDto, FilterParams } from '../types/todo';

const API_BASE = '/api/todos';

export const todoApi = {
  getAll: async (params?: FilterParams): Promise<TodoItem[]> => {
    const searchParams = new URLSearchParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value) searchParams.append(key, value);
      });
    }
    const query = searchParams.toString();
    const url = query ? `${API_BASE}?${query}` : API_BASE;
    const res = await fetch(url);
    if (!res.ok) throw new Error('タスク一覧の取得に失敗しました。');
    return res.json();
  },

  getById: async (id: number): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}`);
    if (!res.ok) throw new Error('タスクの取得に失敗しました。');
    return res.json();
  },

  create: async (data: CreateTodoDto): Promise<TodoItem> => {
    const res = await fetch(API_BASE, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    });
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    return res.json();
  },

  update: async (id: number, data: UpdateTodoDto): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    });
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    return res.json();
  },

  delete: async (id: number): Promise<void> => {
    const res = await fetch(`${API_BASE}/${id}`, {
      method: 'DELETE',
    });
    if (!res.ok) throw new Error('タスクの削除に失敗しました。');
  },

  toggleComplete: async (id: number): Promise<TodoItem> => {
    const res = await fetch(`${API_BASE}/${id}/toggle`, {
      method: 'PATCH',
    });
    if (!res.ok) throw new Error('完了状態の切替に失敗しました。');
    return res.json();
  },
};