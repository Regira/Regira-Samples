import type { AxiosInstance } from "axios"
import { EntityServiceBase, type IConfig } from "@regira/modules/vue/entities"
import Entity from "./Entity"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // Keep this IDEMPOTENT — it runs inside computeds (fromPool, FormModalButton.modalTitle). Return an
    // existing instance untouched, and guard every conversion you add. Dates: liftDates (imported beside
    // EntityServiceBase) converts only a string, so it is guarded already:
    //   liftDates(e, "publishedOn", "dueOn")
    // and owned-collection lifts, where a fresh array is a mutation just like a fresh Date:
    //   if (e.children?.some((row) => !(row instanceof Child))) e.children = e.children.map((row) => Child.create(row))
    // An unconditional conversion throws "Maximum recursive updates exceeded" against a LIBRARY component.
    override toEntity(item: object): Entity {
        if (item instanceof Entity) return item
        const e = Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        // only created/lastModified are hydrated by the base class
        if (typeof (e as any).startDate === "string") e.startDate = new Date((e as any).startDate)
        if (typeof (e as any).endDate === "string") e.endDate = new Date((e as any).endDate)
        return e
    }
}

export default EntityService
