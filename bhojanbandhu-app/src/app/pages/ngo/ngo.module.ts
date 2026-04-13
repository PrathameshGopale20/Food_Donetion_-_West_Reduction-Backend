import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { IonicModule } from '@ionic/angular';

import { NgoPageRoutingModule } from './ngo-routing.module';

import { NgoPage } from './ngo.page';
import { SharedModule } from '../../shared/shared.module';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    IonicModule,
    SharedModule,
    NgoPageRoutingModule
  ],
  declarations: [NgoPage]
})
export class NgoPageModule {}
