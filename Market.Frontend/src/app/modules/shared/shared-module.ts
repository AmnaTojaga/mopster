import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { materialModules } from './material-modules';
import { DialogHelperService } from './services/dialog-helper.service';
import { FitPaginatorBarComponent } from './components/fit-paginator-bar/fit-paginator-bar.component';
import { FitConfirmDialogComponent } from './components/fit-confirm-dialog/fit-confirm-dialog.component';
import { FitLoadingBarComponent } from './components/fit-loading-bar/fit-loading-bar.component';
import { FitTableSkeletonComponent } from './components/fit-table-skeleton/fit-table-skeleton.component';
import { FitFieldErrorComponent } from './components/fit-field-error/fit-field-error.component';
import { StoreHeaderComponent } from './components/store-header/store-header.component';

@NgModule({
  declarations: [
    FitPaginatorBarComponent,
    FitConfirmDialogComponent,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitFieldErrorComponent,
    StoreHeaderComponent,
  ],
  imports: [
    CommonModule,
    // routerLink in StoreHeaderComponent (directives only, no routes)
    RouterModule,
    ReactiveFormsModule,
    FormsModule,
    TranslatePipe,
    ...materialModules,
  ],
  providers: [DialogHelperService],
  exports: [
    FitPaginatorBarComponent,
    CommonModule,
    ReactiveFormsModule,
    TranslatePipe,
    FormsModule,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitFieldErrorComponent,
    StoreHeaderComponent,
    materialModules,
  ],
})
export class SharedModule {}
