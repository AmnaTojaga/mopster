import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';

@NgModule({
  declarations: [AdminLayoutComponent, AdminSettingsComponent],
  imports: [
    AdminRoutingModule,
    SharedModule,
    // "My profile" (/admin/profile) - the same page as /client/profile
    AccountModule,
  ],
})
export class AdminModule {}
