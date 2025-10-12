import { Component, OnInit } from '@angular/core';
import { NavItem } from '../../domain/nav-item/nav-item';

@Component({
  selector: 'app-home',
  templateUrl: './home.page.html',
  styleUrls: ['./home.page.scss'],
  standalone: false
})
export class HomePage implements OnInit {
  showFiller = false;

  menuItens: NavItem[] = [
    {
      displayName: 'App',
      iconName: 'assignment',
      route: 'app',
      id: 1
    }
  ];

  menuAdminItens: NavItem[] = [
    {
      displayName: 'Cost Center',
      iconName: 'business_center',
      route: 'costcenter',
      id: 1
    },
    {
      displayName: 'Database',
      iconName: 'storage',
      route: 'database',
      id: 2
    }
  ];

  constructor() {}

  ngOnInit(): void {}

  trackById(index: number, item: NavItem): number {
    return item.id!;
  }
}