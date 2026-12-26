<template>
    <!-- Built-ins are the slice defaults — hand-rolling feedback/buttons/tabs/debug/owned-row editors is a deviation (see entities.card). -->
    <form @submit.prevent="handleSubmit">
        <!-- Action bar: save/delete buttons, the back-to-overview link (a page form must offer the way back), feedback. -->
        <!-- order-*: on md+ the overview / pop-out link moves to the END of the row (order-md-3) and the
             feedback fills the middle — without them both land mid-row, next to the save buttons. -->
        <div class="row form-toolbar align-items-center mb-3">
            <div class="col col-md-auto order-1">
                <FormButtonsRow
                    :item="item"
                    :readonly="readonly"
                    :feedback="feedback"
                    :show-delete="!!item && !isNewEntity(item.$id)"
                    :labels="{ save: $t('save'), cancel: $t('cancel'), delete: $t('delete'), restore: $t('restore') }"
                    :modal-title="$t('delete')"
                    @cancel="handleCancel"
                    @remove="handleRemove"
                    @restore="handleRestore"
                >
                    <template #delete>{{ $t("deleteItem", { title: item?.$title }) }}</template>
                </FormButtonsRow>
            </div>
            <div class="col-auto order-2 order-md-3">
                <!-- In a modal (isPopup) there is no overview to return to — offer a pop-out to the full page instead. -->
                <RouterLink
                    v-if="isPopup"
                    :to="{ name: `${config.key}Details`, params: { id: item.$id } }"
                    target="_blank"
                    class="btn btn-outline-secondary"
                    :title="$t('popOut')"
                >
                    <Icon name="popOut" />
                </RouterLink>
                <RouterLink v-else-if="overviewUrl" :to="overviewUrl" class="btn btn-outline-info" :aria-label="$t('overview')">
                    <Icon name="list" /> <span class="d-none d-md-inline ms-1">{{ $t("overview") }}</span>
                </RouterLink>
            </div>
            <!-- useForm drives `feedback` (Saving… → Saved / 400 field-map); render it here or the save shows nothing. -->
            <div class="col-md order-3 order-md-2"><Feedback :feedback="feedback" /></div>
        </div>

        <!-- Heavier form? Wrap sections in <TabContainer :tabs="tabs" :active="initialTab" :use-route-nav="!isPopup">
             with one <template #key> per Tab.create(...) — see entities.advanced.example.md §5. -->
        <FormSection :title="$t('creditPolicy')" :readonly="readonly">
            <div class="row g-3">
                <div class="col-6 col-md-4">
                    <FormLabel :label="$t('year')" />
                    <input v-model.number="item.year" type="number" min="2000" max="2100" :readonly="readonly || item.id > 0" class="form-control" required />
                </div>
                <div class="col-6 col-md-4">
                    <FormLabel :label="$t('annualCredits')" />
                    <input v-model.number="item.annualCredits" type="number" step="0.5" min="0" :readonly="readonly" class="form-control" required />
                </div>
                <div class="col-6 col-md-4">
                    <FormLabel :label="$t('reservedCredits')" />
                    <input v-model.number="item.reservedCredits" type="number" step="0.5" min="0" :readonly="readonly" class="form-control" required />
                    <div class="form-text">{{ $t("reservedCreditsHelp") }}</div>
                </div>
                <div class="col-6 col-md-4">
                    <FormLabel :label="$t('maxCarryOver')" />
                    <input v-model.number="item.maxCarryOver" type="number" step="0.5" min="0" :readonly="readonly" class="form-control" required />
                </div>
                <div class="col-6 col-md-4">
                    <FormLabel :label="$t('minBalance')" />
                    <input v-model.number="item.minBalance" type="number" step="0.5" max="0" :readonly="readonly" class="form-control" required />
                    <div class="form-text">{{ $t("minBalanceHelp") }}</div>
                </div>
                <div class="col-6 col-md-4 d-flex align-items-center">
                    <div class="form-check form-switch mt-md-3">
                        <input id="creditYearClosed" v-model="item.isClosed" type="checkbox" class="form-check-input" :disabled="readonly" />
                        <label for="creditYearClosed" class="form-check-label">{{ $t("isClosed") }}</label>
                    </div>
                </div>
                <div class="col-12">
                    <FormLabel :label="$t('notes')" />
                    <textarea v-model="item.notes" :readonly="readonly" class="form-control" rows="2" maxlength="1000"></textarea>
                </div>
                <div class="col-12">
                    <div class="alert alert-light border small mb-0">
                        <i class="bi bi-info-circle me-1"></i>{{ $t("freeCreditsFormula", { free: item.annualCredits - item.reservedCredits }) }}
                    </div>
                </div>
            </div>
        </FormSection>

        <!-- <Debug> dumps the live payload, self-gated on $isDebug (?debug=1) — inert in production; curate the payload. -->
        <Debug :modelValue="{ item }" />
    </form>
</template>

<script setup lang="ts">
import { RouterLink, type RouteRecordRaw } from "vue-router"
import { Feedback, FormButtonsRow, FormSection, FormLabel, Icon } from "@regira/modules/vue/ui"
import { Debug } from "@regira/modules/vue/debug"
import { useForm, type FormEmits, formDefaults, isNewEntity } from "@regira/modules/vue/entities"
import config from "../config/config"
import Entity from "../data/Entity"
import useEntityStore from "../data/store"

interface Emits extends /* @vue-ignore */ FormEmits<Entity> {}
const emit = defineEmits<Emits>()
const props = withDefaults(
    defineProps<{ modelValue: Entity; readonly?: boolean; overviewUrl?: string | RouteRecordRaw; isPopup?: boolean; initialTab?: string }>(),
    { ...formDefaults }
)

const { service: entityService } = useEntityStore()
const { item, feedback, handleCancel, handleSubmit, handleRemove, handleRestore } = useForm<Entity>({ entityService, props, emit })
// the form's handleRemove() takes NO argument (it removes item.value) — unlike the overview's handleRemove(item)
</script>
