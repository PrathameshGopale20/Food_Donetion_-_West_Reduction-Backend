import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-priority-chip',
  templateUrl: './priority-chip.component.html',
  styleUrls: ['./priority-chip.component.scss'],
  standalone: false
})
export class PriorityChipComponent {
  @Input() urgency: string | null | undefined = '';

  get normalized(): 'High' | 'Medium' | 'Low' | 'Critical' | 'Unknown' {
    const u = (this.urgency ?? '').trim();
    switch (u.toLowerCase()) {
      case 'high':
        return 'High';
      case 'medium':
        return 'Medium';
      case 'low':
        return 'Low';
      case 'critical':
        return 'Critical';
      default:
        return 'Unknown';
    }
  }

  get color(): string {
    switch (this.normalized) {
      case 'High':
      case 'Critical':
        return 'danger';
      case 'Medium':
        return 'warning';
      case 'Low':
        return 'success';
      default:
        return 'medium';
    }
  }

  get emoji(): string {
    switch (this.normalized) {
      case 'High':
      case 'Critical':
        return '🔴';
      case 'Medium':
        return '🟡';
      case 'Low':
        return '🟢';
      default:
        return '⚪';
    }
  }

  get translateKey(): string {
    switch (this.normalized) {
      case 'High':
        return 'COMMON.PRIORITY.HIGH';
      case 'Medium':
        return 'COMMON.PRIORITY.MEDIUM';
      case 'Low':
        return 'COMMON.PRIORITY.LOW';
      case 'Critical':
        return 'COMMON.PRIORITY.CRITICAL';
      default:
        return 'COMMON.STATUS';
    }
  }
}
