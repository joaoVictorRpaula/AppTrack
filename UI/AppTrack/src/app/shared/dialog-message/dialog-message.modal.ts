import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

export interface Options {
  iconStatus: 'good' | 'warning' | 'error' | string;
  message: string;
  showCancelButton?: boolean;
}

@Component({
  selector: 'app-dialog-message',
  templateUrl: './dialog-message.modal.html',
  styleUrls: ['./dialog-message.modal.scss'],
    standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule
  ]
})
export class DialogMessageModal implements OnInit {

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: Options,
    public dialogRef: MatDialogRef<DialogMessageModal>
  ) { }

  ngOnInit() {}

  closeDialog(confirm: boolean) {
    this.dialogRef.close(confirm);
  }

  iconMap: Record<string, string> = {
    good: 'check_circle',
    warning: 'warning',
    error: 'error',
    default: 'info'
  };

  iconClassMap: Record<string, string> = {
    good: 'icon-good',
    warning: 'icon-warning',
    error: 'icon-error',
    default: 'icon-default'
  };

  getIcon(): string {
    return this.iconMap[this.data.iconStatus] || this.iconMap['default'];
  }

  getIconClass(): string {
    return this.iconClassMap[this.data.iconStatus] || this.iconClassMap['default'];
  }
}