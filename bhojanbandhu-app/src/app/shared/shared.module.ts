import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IonicModule } from '@ionic/angular';
import { TranslateModule } from '@ngx-translate/core';

import { PriorityChipComponent } from './priority-chip/priority-chip.component';
import { NotificationsPopoverComponent } from './notifications-popover/notifications-popover.component';

/**
 * Shared UI for feature pages: Ionic + ngx-translate + reusable widgets.
 * Do not import standalone-only symbols here; use TranslateModule (not a custom translate pipe).
 */
@NgModule({
  declarations: [PriorityChipComponent, NotificationsPopoverComponent],
  imports: [CommonModule, IonicModule, TranslateModule],
  exports: [PriorityChipComponent, NotificationsPopoverComponent, TranslateModule]
})
export class SharedModule {}
