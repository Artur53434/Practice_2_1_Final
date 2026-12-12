import { mount } from '@vue/test-utils';
import { describe, expect, it } from 'vitest';
import StickerBadge from '@/components/StickerBadge.vue';

describe('StickerBadge', () => {
  it('renders the green style and caption for Green', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Green', totalAmount: 300 } });

    expect(wrapper.classes()).toContain('sticker--green');
    expect(wrapper.text()).toContain('экономно');
  });

  it('renders the yellow style and caption for Yellow', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Yellow', totalAmount: 2000 } });

    expect(wrapper.classes()).toContain('sticker--yellow');
    expect(wrapper.text()).toContain('пределах обычного');
  });

  it('renders the red style and caption for Red', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Red', totalAmount: 2000.01 } });

    expect(wrapper.classes()).toContain('sticker--red');
    expect(wrapper.text()).toContain('затратным');
  });

  it('renders the formatted amount', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Green', totalAmount: 300 } });

    expect(wrapper.text()).toContain('₽');
  });

  it('renders the date caption when a date is provided', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Green', totalAmount: 300, date: '2025-03-07' } });

    expect(wrapper.text()).toContain('07.03.2025');
  });

  it('exposes the sticker through role=status for screen readers', () => {
    const wrapper = mount(StickerBadge, { props: { sticker: 'Green', totalAmount: 0 } });

    expect(wrapper.attributes('role')).toBe('status');
  });
});
