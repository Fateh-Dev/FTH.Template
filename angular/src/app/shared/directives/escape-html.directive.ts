import { Directive, ElementRef, Input, OnChanges, inject } from '@angular/core';

/**
 * Replacement for the legacy `escape-html.js` helper.
 * Renders untrusted text safely by setting it as element.textContent,
 * which the browser will not parse as HTML.
 *
 * Usage: <span [escapeHtml]="userInput"></span>
 */
@Directive({
  selector: '[escapeHtml]',
  standalone: true,
})
export class EscapeHtmlDirective implements OnChanges {
  @Input('escapeHtml') value: string | null = '';

  private readonly el = inject<ElementRef<HTMLElement>>(ElementRef);

  ngOnChanges(): void {
    this.el.nativeElement.textContent = this.value ?? '';
  }
}
