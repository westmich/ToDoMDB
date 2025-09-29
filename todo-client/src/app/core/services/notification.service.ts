import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type NotificationType = 'success' | 'info' | 'warning' | 'danger';

export interface NotificationMessage {
  id: number;
  type: NotificationType;
  text: string;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly messagesSubject = new BehaviorSubject<NotificationMessage[]>([]);
  readonly messages$ = this.messagesSubject.asObservable();

  private counter = 0;

  success(text: string) {
    this.push('success', text);
  }

  info(text: string) {
    this.push('info', text);
  }

  warning(text: string) {
    this.push('warning', text);
  }

  error(text: string) {
    this.push('danger', text);
  }

  remove(id: number) {
    const current = this.messagesSubject.getValue();
    this.messagesSubject.next(current.filter((message) => message.id !== id));
  }

  clear() {
    this.messagesSubject.next([]);
  }

  private push(type: NotificationType, text: string) {
    const message: NotificationMessage = {
      id: ++this.counter,
      type,
      text
    };

    const current = this.messagesSubject.getValue();
    this.messagesSubject.next([...current, message]);

    setTimeout(() => this.remove(message.id), 5000);
  }
}