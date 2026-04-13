import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { IonicModule } from '@ionic/angular';

import { DonorPageRoutingModule } from './donor-routing.module';

import { DonorPage } from './donor.page';
import { SharedModule } from '../../shared/shared.module';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    IonicModule,
    SharedModule,
    DonorPageRoutingModule
  ],
  declarations: [DonorPage]
})
export class DonorPageModule {}
