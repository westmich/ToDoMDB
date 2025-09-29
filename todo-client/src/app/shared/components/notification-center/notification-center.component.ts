import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NotificationService } from '../../../core/services/notification.service';

@Component({
  selector: 'app-notification-center',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notification-center.component.html',
  styleUrl: './notification-center.component.scss'
})
export class NotificationCenterComponent {
  private readonly notifications = inject(NotificationService);
  readonly messages$ = this.notifications.messages$;

  trackById = (_: number, item: { id: number }) => item.id;

  dismiss(id: number) {
    this.notifications.remove(id);
  }
}