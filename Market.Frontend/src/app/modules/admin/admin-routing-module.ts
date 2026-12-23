import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // Application settings
      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      // My profile (the same page as /client/profile, declared in AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },

      // Default admin route
      {
        path: '',
        redirectTo: 'settings',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}