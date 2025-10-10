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
      iconName: 'sell',
      route: 'app',
      id: 1
    },
    {
      displayName: 'Produtos',
      iconName: 'inventory_2',
      route: 'produto',
      id: 2
    },
    {
      displayName: 'Clientes',
      iconName: 'person',
      route: 'cliente',
      id: 3
    }
  ];

  constructor() {}

  ngOnInit(): void {}

  trackById(index: number, item: NavItem): number {
    return item.id!;
  }
}